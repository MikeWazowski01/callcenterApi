using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.Common.Helpers.Response
{
    public class Pagination<T>
    {
        public T elements { get; set; }
        public int page { get; set; }
        public int from { get; set; }
        public int totalPage { get; set; }
        public int pageSize { get; set; }
        public int totalRecords { get; set; }
    }

    public class Response<T>
    {
        public T data { get; set; }
        public string message { get; set; }
        public bool showMessage { get; set; }
    }
}
