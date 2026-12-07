// 这个文件负责定义接口
public interface IApiService
{
    Task<T?> GetAsync<T>(
        string path,
        CancellationToken cancellationToken = default);

    Task<TResponse?> PostAsync<TRequest, TResponse>(
        string path,
        TRequest value,
        CancellationToken cancellationToken = default);

    Task<TResponse?> PutAsync<TRequest, TResponse>(
    string path,
    TRequest value,
    CancellationToken cancellationToken = default);

    Task PutAsync<TRequest>(
        string path,
        TRequest value,
        CancellationToken cancellationToken = default);
}