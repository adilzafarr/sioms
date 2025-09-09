
namespace SIOMS.Utilities
{
    public static class DbKeys
    {
        public const string ConnectionString = "DefaultConnection";
        public static class StoredProcedures
        {
            public static class User
            {
                public const string GetByUsername = "dbo.usp_User_GetByUsername";
                public const string GetById = "dbo.usp_User_GetById";
                public const string Create = "dbo.usp_User_Create";
                public const string Exists = "dbo.usp_User_Exists";
                public const string GetAll = "dbo.usp_User_GetAll";
                public const string UpdateRole = "dbo.usp_User_UpdateRole";
                public const string GetRoleByName = "dbo.usp_Role_GetIdByName";
            }
            public static class Warehouse
            {
                public const string AssignManager = "dbo.usp_Warehouse_AssignManager";
                public const string GetWarehouseManager = "dbo.usp_User_GetWarehouseManagers";
                public const string GetById = "dbo.usp_Warehouse_GetById";
                public const string GetAll = "dbo.usp_Warehouse_GetAll";
                public const string Create = "dbo.usp_Warehouse_Create";
            }
            public static class Product
            {
                public const string GetById = "dbo.usp_Product_GetById";
                public const string GetAll = "dbo.usp_Product_GetAll";
                public const string Create = "dbo.usp_Product_Create";

            }
            public static class Parameters
            {
                public const string Username = "@Username";
                public const string UserId = "@UserId";
                public const string Password = "@PasswordHash";
                public const string RoleId = "@RoleId";
                public const string RoleName = "@RoleName";
                public const string WarehouseId = "@WarehouseId";
            }
        }
    }
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Manager = "Warehouse Manager";
        public const string Sales = "Sales Rep";
        public const string Customer = "Customer";
    }
    public static class JwtKeys
    {
        public const string UserId = "UserId";
        public const string Username = "username";
        public const string Role = "role";
    }
    public static class Default
    {
        public const string UserRole = "4";
    }
}