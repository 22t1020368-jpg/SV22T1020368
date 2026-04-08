using Microsoft.Data.SqlClient;

namespace SV22T1020368.Admin.AppCodes
{

    /// <summary>
    /// Biểu diễn dữ liệu trả vè của các API (thành công, lỗi, dữ liệu trả về,...)
    /// </summary>
    public class ApiResult
    {
        public ApiResult(int code, string message = "") {
          Code = code;
          Message = message;
        }
        /// <summary>
        /// Ma ket qua tra ve cua API (0: thanh cong, khac 0: loi)
        /// </summary>
        public int Code { get; set; } = 0;
        /// <summary>
        /// Thong bao loi (neu co) cua API
        /// </summary>
        public string Message { get; set; } = "";
    }
}
