namespace CastingCompany.Interface
{
    public interface IApiService
    {
        Task<T> GetAsync<T>(string url);

        Task<TResponse> PostAsync<TRequest, TResponse>(
            string url, TRequest data);

        Task PutAsync<TRequest>(string url, TRequest data);

        Task DeleteAsync(string url);
    }
}
