using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;

namespace UP02_Prokofev
{
    public partial class Entities
    {
        private static Entities _context;

        /// <summary>
        /// Общий контекст базы данных
        /// </summary>
        /// <returns>Контекст Entities</returns>
        public static Entities GetContext()
        {
            if (_context == null)
                _context = new Entities();
            return _context;
        }

        /// <summary>
        /// Отмена несохранённых изменений после ошибки записи в базу
        /// </summary>
        public static void CancelChanges()
        {
            foreach (DbEntityEntry entry in GetContext().ChangeTracker.Entries().ToList())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.State = EntityState.Detached;
                }
                else if (entry.State != EntityState.Unchanged)
                {
                    // возвращаем значения из базы
                    entry.State = EntityState.Unchanged;
                    entry.Reload();
                }
            }
        }
    }
}
