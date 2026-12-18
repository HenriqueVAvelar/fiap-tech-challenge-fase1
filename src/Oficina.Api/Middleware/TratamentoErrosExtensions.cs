namespace Oficina.Api.Middleware;

public static class TratamentoErrosExtensions
{
    public static IApplicationBuilder UseTratamentoErros(this IApplicationBuilder app)
        => app.UseMiddleware<TratamentoErrosMiddleware>();
}
