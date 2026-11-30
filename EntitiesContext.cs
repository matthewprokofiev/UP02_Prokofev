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
    }
}
