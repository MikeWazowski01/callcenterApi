using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.Common.Exceptions
{
    [Serializable()]
    public class BaseException : Exception
    {
        public BaseException() : base()
        {
        }

        protected BaseException(string message) : base(message)
        {
        }

        protected BaseException(string message, Exception innerException) : base(message, innerException)
        {
        }



        protected BaseException(SerializationInfo info, StreamingContext context) : base(info, context) { }

        public string Title { get; set; } = string.Empty;
        public HttpStatusCode StatusCode { get; set; }
    }
}
