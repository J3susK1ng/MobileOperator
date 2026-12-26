using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using Operator.Interfaces.DTO;
using Operator.Interfaces.Services;

namespace Operator.Wpf.ViewModels
{
    public sealed class TariffsViewModel : TabViewModel
    {
        private readonly IDirectoryService api;

        public TariffsViewModel(IDirectoryService api)
        {
            this.api = api;
        }

        private List<TariffDto> Plans { get; set; }
        internal void Load(List<TariffDto> plans)
        {
            Plans = plans;
            Notify();
        }

        private int planFilter;
        public int PlanFilter
        {
            get { return planFilter; }
            set { planFilter = value; Notify(nameof(FilteredPlans)); }
        }
        public List<TariffDto> FilteredPlans
        {
            get
            {
                return (Plans ?? new List<TariffDto>())
                    .Where(t => planFilter <= 0 || t.Corporate == (planFilter == 2)).ToList();
            }
        }
        public TariffDto PickedPlan { get; set; }
        private long editingPlan;
        public string PlanTitle { get { return editingPlan == 0 ? "Новый тариф" : "Изменение тарифа № " + editingPlan; } }
        public string PlanName { get; set; }
        public bool Corporate { get; set; }
        public string Fee { get; set; } = "0";
        public string City { get; set; } = "0";
        public string Inter { get; set; } = "0";
        public string World { get; set; } = "0";
        public string Mb { get; set; } = "0";

        private void ResetPlan()
        {
            editingPlan = 0; PlanName = ""; Corporate = false; Fee = City = Inter = World = Mb = "0";
        }
        public ICommand NewPlan { get { return Cmd(ResetPlan); } }
        public ICommand EditPlan
        {
            get
            {
                return Cmd(() =>
                {
                    var t = PickedPlan;
                    Need(t != null, "Выберите строку тарифа.");
                    editingPlan = t.Id; PlanName = t.Name; Corporate = t.Corporate;
                    Fee = t.Fee.ToString(); City = t.Local.ToString(); Inter = t.Intercity.ToString();
                    World = t.International.ToString(); Mb = t.InternetMb.ToString();
                });
            }
        }
        public ICommand SavePlan
        {
            get
            {
                return Cmd(() =>
                {
                    api.SavePlan(editingPlan, PlanName, Corporate, Fee, City, Inter, World, Mb);
                    ResetPlan(); Saved("Тариф сохранён.");
                });
            }
        }
        public ICommand ArchivePlan
        {
            get
            {
                return Cmd(() =>
                {
                    Need(PickedPlan != null, "Выберите тариф.");
                    if (!Confirm("Скрыть тариф «" + PickedPlan.Name + "» для новых подключений?")) return;
                    api.ArchivePlan(PickedPlan.Id); ResetPlan(); Saved("Тариф в архиве.");
                });
            }
        }
    }
}
