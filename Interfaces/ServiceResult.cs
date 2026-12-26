namespace Pasteleria.Interfaces
{
    public class ServiceResult
    {
        public bool Exito { get; init; }
        public int StatusCode { get; init; }
        public string? Error { get; init; }

        public static ServiceResult Ok(int statusCode = 200) =>
            new() { Exito = true, StatusCode = statusCode };

        public static ServiceResult Fail(int statusCode, string error) =>
            new() { Exito = false, StatusCode = statusCode, Error = error };
    }

    public class ServiceResult<T> : ServiceResult
    {
        public T? Data { get; init; }

        public static ServiceResult<T> Ok(T data, int statusCode = 200) =>
            new() { Exito = true, StatusCode = statusCode, Data = data };

        public static ServiceResult<T> Created(T data) =>
            new() { Exito = true, StatusCode = 201, Data = data };

        public new static ServiceResult<T> Fail(int statusCode, string error) =>
            new() { Exito = false, StatusCode = statusCode, Error = error };
    }
}

