using System.Net;
using System.Runtime.Serialization;


namespace CallCenter.Common.Exceptions
{
    [Serializable]
    public class ExceptionError : BaseException, IInternalErrorException
    {
        public ExceptionError(string message, string element, HttpStatusCode statusCode) : base(string.Format(message + (!string.IsNullOrEmpty(element) ? element : "")))
        {
            Title = "Error Exception";
            StatusCode = statusCode;
        }
        protected ExceptionError(SerializationInfo info, StreamingContext context) : base(info, context) { }
    }


    [Serializable]
    public class ElementNullError : BaseException, IElementNullError
    {
        public ElementNullError(string message, string element, HttpStatusCode statusCode) : base(string.Format(message + (!string.IsNullOrEmpty(element) ? element : "")))
        {
            Title = "Error Exception";
            StatusCode = statusCode;
        }
        protected ElementNullError(SerializationInfo info, StreamingContext context) : base(info, context) { }
    }
    public interface IElementNullError { }



    [Serializable]
    public class SaveError : BaseException, ISaveError
    {
        public SaveError(string message, string element, HttpStatusCode statusCode) : base(string.Format(message + (!string.IsNullOrEmpty(element) ? element : "")))
        {
            Title = "Error Exception";
            StatusCode = statusCode;
        }
        protected SaveError(SerializationInfo info, StreamingContext context) : base(info, context) { }
    }
    public interface ISaveError { }

    [Serializable]
    public class DuplicateElementError : BaseException, IDuplicateElementError
    {
        public DuplicateElementError(string message, string element, HttpStatusCode statusCode) : base(string.Format(message + (!string.IsNullOrEmpty(element) ? element : "")))
        {
            Title = "Error Exception";
            StatusCode = statusCode;
        }
        protected DuplicateElementError(SerializationInfo info, StreamingContext context) : base(info, context) { }
    }
    public interface IDuplicateElementError { }
}
