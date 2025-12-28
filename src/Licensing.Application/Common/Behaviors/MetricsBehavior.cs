namespace Licensing.Application.Common.Behaviors;

using Ardalis.GuardClauses;
using MediatR;
using WorkTrack.Monitoring.Metrics;

/// <summary>
/// Pipeline Behavior для автоматической записи метрик для всех запросов.
/// </summary>
/// <typeparam name="TRequest">Тип запроса.</typeparam>
/// <typeparam name="TResponse">Тип ответа.</typeparam>
public sealed class MetricsBehavior<TRequest, TResponse>(
    IWorkTrackMetrics metrics)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    /// <inheritdoc />
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        Guard.Against.Null(next);

        string requestName = typeof(TRequest).Name;
        string metricName = GetMetricName(requestName);

        using IDisposable? timer = metrics.RecordDuration(
            $"{metricName}.duration",
            new { operation = requestName });

        try
        {
            TResponse response = await next(cancellationToken);

            metrics.IncrementCounter(
                $"{metricName}.success",
                new { status = "success" });

            return response;
        }
        catch (Exception ex)
        {
            metrics.RecordException(
                ex,
                new { operation = requestName });

            metrics.IncrementCounter(
                $"{metricName}.error",
                new { status = "error" });

            throw;
        }
    }

    private static string GetMetricName(string requestName)
    {
        // Преобразует CreatePlanCommand -> plan.create
        // StartTrialCommand -> license.trial.start
        string name = requestName
            .Replace("Command", string.Empty)
            .Replace("Query", string.Empty);

        // Конвертируем PascalCase в snake_case
        return ConvertToSnakeCase(name);
    }

    private static string ConvertToSnakeCase(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return input;
        }

        var result = new System.Text.StringBuilder();
        result.Append(char.ToLowerInvariant(input[0]));

        for (int i = 1; i < input.Length; i++)
        {
            if (char.IsUpper(input[i]))
            {
                result.Append('.');
                result.Append(char.ToLowerInvariant(input[i]));
            }
            else
            {
                result.Append(input[i]);
            }
        }

        return result.ToString();
    }
}
