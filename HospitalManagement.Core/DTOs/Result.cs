using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalManagement.Core.DTOs
{
    public sealed class Result<T>
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public int StatusCode { get; set; } = 0;
    }
}
