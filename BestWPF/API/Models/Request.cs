using System;
using System.Collections.Generic;


namespace BestWPF.API.Models
{
    public partial class Request
    {
        public int RequestId { get; set; }

        public string StartDate { get; set; }

        public int TechId { get; set; }

        public string ProblemDescryption { get; set; } = null;

        public int RequestStatusId { get; set; }

        public string CompletionDate { get; set; } = null;

        public int MasterId { get; set; }

        public int ClientId { get; set; }

        public virtual Tech Tech { get; set; }
        public virtual RequestStatus RequestStatus { get; set; }
        public virtual User Master { get; set; }
        public virtual User Client { get; set; }
    }

    public partial class CreateRequest
    {
        public string StartDate { get; set; }

        public int TechId { get; set; }

        public string ProblemDescryption { get; set; } = null;

        public int RequestStatusId { get; set; }

        public string CompletionDate { get; set; } = null;

        public int MasterId { get; set; }

        public int ClientId { get; set; }
    }

}

