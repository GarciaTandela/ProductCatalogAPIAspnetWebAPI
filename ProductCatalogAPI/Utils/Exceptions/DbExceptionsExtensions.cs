using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ProductCatalogAPI.Utils.Exceptions
{
    public static class DbExceptionsExtensions
    {
        public static string? GetDbErrorCode(this DbUpdateException ex) =>
        ex.InnerException switch
        {
            SqlException sql => sql.Number.ToString(),
            _ => null
        };


        public static bool IsUniqueViolation(this DbUpdateException ex) =>
            ex.GetDbErrorCode() is "2627" or "2601";

        public static bool IsForeignKeyViolation(this DbUpdateException ex) =>
            ex.GetDbErrorCode() is "547";

        public static bool IsNotNullViolation(this DbUpdateException ex) =>
            ex.GetDbErrorCode() is "515";

        public static bool IsCheckViolation(this DbUpdateException ex) =>
            ex.GetDbErrorCode() is "547";

        public static bool IsStringTooLong(this DbUpdateException ex) =>
            ex.GetDbErrorCode() is "8152";

        public static bool IsNumericOverflow(this DbUpdateException ex) =>
            ex.GetDbErrorCode() is "8115";

        public static bool IsDeadlock(this DbUpdateException ex) =>
            ex.GetDbErrorCode() is "1205";
    }
}
