using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Dtos
{
    public class MainDto
    {
         public int Id {get; set; }
        public string Header { get; set; } = string.Empty;
            public string SupportTitleOne { get; set; } = string.Empty;
        public string SupportTitleTwo { get; set; } = string.Empty;
        public string SupportTextOne { get; set; } = string.Empty;
        public string SupportTextTwo { get; set; } = string.Empty;
        public string CallHeader { get; set; } = string.Empty;
        public string CallText { get; set; } = string.Empty;
        public string ButtonText { get; set; } = string.Empty;
    }
}