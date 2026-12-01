using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace EntityLayer.Concrete
{
    public class DB_Department
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RecId { get; set; }
        public string DepartmentName { get; set; }

        public string DepartmentCode { get; set; }

        public string? Explanation { get; set; }


        [JsonIgnore]
        public ICollection<DB_ChemicalSupplierProducts> ChemicalSupplierProducts { get; set; }

        [JsonIgnore]
        public ICollection<DB_IncomingGoodsTracking> IncomingGoodsTracking { get; set; }

        [JsonIgnore]
        public ICollection<DB_AppUser> AppUsers { get; set; }

        [JsonIgnore]
        public ICollection<DB_RawMaterialIntake> RawMaterialIntakes { get; set; }


        [JsonIgnore]
        public ICollection<DB_BufferGramajProfile> BufferGramajProfiles { get; set; }

        [JsonIgnore]
        public ICollection<DB_PlanningScorBoardView> PlanningScorBoardView { get; set; }

        [JsonIgnore]
        public ICollection<DB_MachineStop> MachineStop { get; set; }

        [JsonIgnore]
        public ICollection<DB_BufferProduction> BufferProduction { get; set; }

        [JsonIgnore]
        public ICollection<DB_WaterPreparationAndConsumption> WaterPreparationAndConsumption { get; set; }

        [JsonIgnore]
        public ICollection<DB_OilAnalysisReport> OilAnalysisReport { get; set; }

        [JsonIgnore]
        public ICollection<DB_WastePaperCost> WastePaperCosts { get; set; }


        [JsonIgnore]
        public ICollection<DB_WastePaperControl> WastePaperControls { get; set; }

        [JsonIgnore]
        public ICollection<DB_SentezAllData> SentezAllData { get; set; }

        [JsonIgnore]
        public ICollection<DB_NaturelGasMeterMonitoring> NaturelGasMeterMonitorings { get; set; }

        [JsonIgnore]
        public ICollection<DB_KazanDailyShiftMonitoring> KazanDailyShiftMonitoring { get; set; }

        [JsonIgnore]
        public ICollection<DB_ElectricMeterLocation> ElectricMeterLocation { get; set; }

        [JsonIgnore]
        public ICollection<DB_CumulativeElectricityConsumption> CumulativeElectricityConsumption { get; set; }


        [JsonIgnore]
        public ICollection<DB_BufferAnalysisReport> BufferAnalysisReports { get; set; }

        [JsonIgnore]
        public ICollection<DB_WaterTreatmentAnalysisResults> WaterTreatmentAnalysisResults { get; set; }

        [JsonIgnore]
        public ICollection<DB_Basin> Basins { get; set; }

        [JsonIgnore]
        public ICollection<DB_DoughPreparationAnalysisResults> DoughPreparationAnalysisResults { get; set; }

        [JsonIgnore]
        public ICollection<DB_SteamConsumption> SteamConsumptions { get; set; }

        [JsonIgnore]
        public ICollection<DB_KazanChemicalsHead> KazanChemicalsHead { get; set; }


        [JsonIgnore]
        public ICollection<DB_ElectricShiftWork> ElectricShiftWork { get; set; }

        [JsonIgnore]
        public ICollection<DB_PurificationChemicalsConsumption> PurificationChemicalsConsumptions { get; set; }

        [JsonIgnore]
        public ICollection<DB_LogisticsTrackingReport> LogisticsTrackingReports { get; set; }


        [JsonIgnore]
        public ICollection<DB_MachineStopPoint> MachineStopPoint { get; set; }


        [JsonIgnore]
        public ICollection<DB_CirculationTankAirPressureMeasurementTurbidity> CirculationTankAirPressureMeasurementTurbidities { get; set; }

        [JsonIgnore]
        public ICollection<DB_StarchAnalysisHeading> StarchAnalysisHeadings { get; set; }


        [JsonIgnore]
        public ICollection<DB_WinderCoilTracking> WinderCoilTrackings { get; set; }

        [JsonIgnore]
        public ICollection<DB_BoilerSteamFeedWaterCondensateData> BoilerSteamFeedWaterCondensateData { get; set; }



        [JsonIgnore]
        public ICollection<DB_WinderCoilLengthControl> WinderCoilLengthControl { get; set; }

        [JsonIgnore]
        public ICollection<DB_DailyShipmentPlan> DailyShipmentPlans { get; set; }

        [JsonIgnore]
        public ICollection<DB_VechileFuelLogs> VechileFuelLogs { get; set; }


        [JsonIgnore]
        public ICollection<DB_LabWork> LabWorks { get; set; }

        [JsonIgnore]
        public ICollection<DB_SalesScale> SalesScales { get; set; }

        [JsonIgnore]
        public ICollection<DB_ElectricMotorTracking> ElectricMotorTrackings { get; set; }

        [JsonIgnore]
        public ICollection<DB_PapperMachineChemical> PapperMachineChemicals { get; set; }

        [JsonIgnore]
        public ICollection<DB_MassWasteSupplier> MassWasteSupplier { get; set; }

        [JsonIgnore]
        public ICollection<DB_MassWasteBalance> MassWasteBalance { get; set; }

        [JsonIgnore]
        public ICollection<DB_DoughPreparation> DoughPreparations { get; set; }

        [JsonIgnore]
        public ICollection<DB_BoilerOperationandChemicalConsumption> BoilerOperationandChemicalConsumption { get; set; }


        [JsonIgnore]
        public ICollection<DB_KazanEnergyConsumption> KazanEnergyConsumption { get; set; }

        [JsonIgnore]
        public ICollection<DB_ShipmentOrderPlan> ShipmentOrderPlan { get; set; }

        [JsonIgnore]
        public ICollection<DB_MachineStopReason> MachineStopReason { get; set; }


        [JsonIgnore]
        public ICollection<DB_MachineStopEquipment> MachineStopEquipment { get; set; }

        public DateTime? InsertDate { get; set; }

        public DateTime? UpdateDate { get; set; }


        public DateTime? DeleteDate { get; set; }
        public Int16? InUse { get; set; }

        public int? DeletedBy { get; set; }

        public int? UpdatedBy { get; set; }


    }
}
