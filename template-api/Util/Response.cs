//version 1.0

namespace TemplateApi.Util;

public class Response<T>
{
    public bool success { get; set; } = false;
    public String message { get; set; }
    public T data { get; set; }
}
