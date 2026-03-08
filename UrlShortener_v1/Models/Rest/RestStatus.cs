namespace ASP_PV411.Models.Rest
{
    public class RestStatus
    {
        public bool IsOk { get; set; }
        public int Code { get; set; }
        public string Phrase { get; set; } = null!;
        public static readonly RestStatus Ok = new() { IsOk = true, Code = 200, Phrase = "OK"};
        public static readonly RestStatus NotFound = new() { IsOk = false, Code = 404, Phrase = "Not Found"};
        public static readonly RestStatus Unauthorized = new() { IsOk = false, Code = 401, Phrase = "Unauthorized"};
        public static readonly RestStatus Conflict = new() { IsOk = false, Code = 409, Phrase = "URL already exists"};
        public static readonly RestStatus BadRequest = new() { IsOk = false, Code = 400, Phrase = "Bad request"};
    }
}
