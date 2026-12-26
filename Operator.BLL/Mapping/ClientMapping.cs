using System;
using System.Linq.Expressions;
using Operator.Domain;
using Operator.Interfaces.DTO;

namespace Operator.BLL.Mapping
{
    internal static class ClientMapping
    {
        public static readonly Expression<Func<Subscriber, Client>> ToDto = x => new Client
        {
            Id = x.Id, Name = x.Name, Phone = x.Phone, Company = x.Company,
            TariffId = x.TariffId, Plan = x.CurrentTariff.Name, Balance = x.Balance,
            Active = x.Active
        };
    }
}
