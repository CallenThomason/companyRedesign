using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Models
{
    public class ReviewModel : BaseEntity
    {
        public string Name {get; set;} = string.Empty; 
        public string Review {get; set;} = string.Empty; 
    }
}