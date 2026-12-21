using System;
using System.Collections.Generic;
using System.Text;

namespace AutomatedVisualInspection.Core.Entities
{
    public class InspectionDataResult
    {
        public int Id { get; set; }
        public string PartNumber { get; set; } = string.Empty;
        public Guid BatchNumber { get; set; }
        public int TotalInspections { get; set; }
        public int TotalGood { get; set; }
        public int TotalNg { get; set; }
        public decimal TotalYield { get; set; }
        public double CycleTime { get; set; }
        public DateTime InspectionDate { get; set; }
    }
}
