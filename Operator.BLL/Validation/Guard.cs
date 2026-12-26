using System;
using Operator.Domain;
using Operator.Interfaces.Repositories;

namespace Operator.BLL.Validation
{
    internal static class Guard
    {
        internal static void Check(bool ok, string error)
        {
            if (!ok) throw new InvalidOperationException(error);
        }

        internal static Subscriber Active(IUnitOfWork db, long id)
        {
            Subscriber c = db.Clients.GetById(id);
            Check(c != null && c.Active, "Абонент не найден или заблокирован.");
            return c;
        }

        internal static void Dates(DateTime a, DateTime b)
        {
            Check(a.Date <= b.Date && a.Date > DateTime.MinValue.Date && b.Date < DateTime.MaxValue.Date,
                "Проверьте начало и конец периода.");
        }

        internal static void Fresh(IUnitOfWork db, Guid key)
        {
            Check(key != Guid.Empty, "Отсутствует ключ операции.");
            Check(!db.Entries.OperationExists(key),
                "Операция с этим ключом уже учтена. Проверьте историю и обновите данные.");
        }
    }
}
