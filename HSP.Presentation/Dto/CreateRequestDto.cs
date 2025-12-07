using HSP.DAL.Migrations;
using HSP.DAL.Model;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HSP.Presentation.Dto
{
    public class CreateRequestDto
    {
        public  string ProviderName { get; set; }
        public  string ProviderId { get; set; }
        public string ServiceId { get; set; }
        public string ServiceName { get; set; }
        public DateTime ReservationDate { get; set; }
        public string ?Description { get; set; }

    }
}


