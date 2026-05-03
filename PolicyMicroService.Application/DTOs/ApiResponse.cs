using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PolicyMicroService.Application.DTOs
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; }

        public T Data {  get; set; }

        public string Error {  get; set; }



        public static ApiResponse<T> SuccessResponse(T data, string Message) {
            return new ApiResponse<T> {

                Success = true,
                Message = Message,
                Data = data,
            Error = null
            };
        
        }
        public static ApiResponse<T> ErrorResponse(string Message) {
            return new ApiResponse<T>
            {
                Success = false,
                Message = Message,
                Data = default,
                Error = Message
            };
        
        }
    }
}
