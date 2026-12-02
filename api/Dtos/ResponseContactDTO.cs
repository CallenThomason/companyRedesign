using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Dtos
{
    public class ResponseContactDTO
    {
        public int Id {get; set;}
        public string Header {get; set;} = string.Empty;
        public string Tagline1 {get; set;} = string.Empty;  
        public string Tagline2 {get; set;} = string.Empty;
        public string Social {get; set;} = string.Empty;
        public string Location {get; set;} = string.Empty;
        public string Loc_Tagline {get; set;} = string.Empty;
        public string Call {get; set;} = string.Empty;
        public string Phone {get; set;} = string.Empty;
    }
}