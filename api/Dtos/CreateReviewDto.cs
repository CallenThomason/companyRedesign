using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Dtos
{
    public class CreateReviewDto
    {
        public string Name {get; set;} = string.Empty; 
        public string Review {get; set;} = string.Empty; 
    }
}