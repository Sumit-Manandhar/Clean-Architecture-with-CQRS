using System.Net;

namespace Template.Shared.CommonModels
{
    public class ResponseModel<T> where T : class
    {
        public bool Successed { get { return StatusCode == HttpStatusCode.OK; } }
        public HttpStatusCode StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
    }
}
