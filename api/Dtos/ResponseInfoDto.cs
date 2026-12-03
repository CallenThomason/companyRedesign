using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Dtos
{
    public class ResponseInfoDto
    {
        public int Id {get; set;}
        public string Title {get; set;} = string.Empty; 
        public string Disc {get; set;} = string.Empty;

        public string Choice {get; set;} = string.Empty;
        public string StepOne {get; set;} = string.Empty;
        public string StepTwo {get; set;} = string.Empty;
        public string StepThree {get; set;} = string.Empty;
        public string StepFour {get; set;} = string.Empty;

          public string SubTextOne {get; set;} = string.Empty;
        public string SubTextTwo {get; set;} = string.Empty;
        public string SubTextThree {get; set;} = string.Empty;
        public string SubTextFour {get; set;} = string.Empty;
    }
}