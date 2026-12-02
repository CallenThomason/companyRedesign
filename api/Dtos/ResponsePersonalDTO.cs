using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Dtos
{
    public class ResponsePersonalDTO
    {
        public int Id {get; set;}
        public string Header {get; set;} = string.Empty;
        public string Header2 {get; set;} = string.Empty;
        public string Header2_tag {get; set;} = string.Empty;
        public string Header3 {get; set;} = string.Empty;
        public string Header3_tag {get; set;} = string.Empty;
        public string Name {get; set;} = string.Empty;
        public string Button_txt {get; set;} = string.Empty;

    }
}