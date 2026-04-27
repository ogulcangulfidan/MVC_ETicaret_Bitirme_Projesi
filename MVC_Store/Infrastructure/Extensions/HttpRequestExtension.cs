namespace MVC_Store.Infrastructure.Extensions
{
    public static class HttpRequestExtension
    {
        //HttpRequest sınıfına PathAndQuery adında bir extension method ekliyoruz. Bu method, HttpRequest'in Path ve QueryString özelliklerini birleştirerek tam bir URL yolu döndürüyor.
        public static string PathAndQuery(this HttpRequest httpRequest)
        {
            return httpRequest.QueryString.HasValue ? $"{httpRequest.Path}{httpRequest.QueryString}"
                : httpRequest.Path.ToString();
        }
    }
}
