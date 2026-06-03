using System.Collections.ObjectModel;

namespace Template.Shared.Authorization
{
    public static class DefaultActions
    {
        public const string View = nameof(View);
        public const string Create = nameof(Create);
        public const string Update = nameof(Update);
        public const string Delete = nameof(Delete);
    }

    public static class DefaultResource
    {
        public const string Product = nameof(Product);

    }
    public static class DefaultPermissions
    {
        private static readonly DefaultPermission[] _all = BuildPermissions();
        public static IReadOnlyList<DefaultPermission> All { get; } = new ReadOnlyCollection<DefaultPermission>(_all);

        private static DefaultPermission[] BuildPermissions()
        {
            string[] actions = new[]
            {
                DefaultActions.View,
                DefaultActions.Create,
                DefaultActions.Update,
                DefaultActions.Delete
            };
            string[] resources = new[]
            {
                DefaultResource.Product,
            };
            var list = new List<DefaultPermission>();

            foreach (var resource in resources)
            {
                foreach (var action in actions)
                {
                    list.Add(new DefaultPermission(
                        Description: action,
                        Action: action,
                        Resource: resource
                    ));
                }
            }
            return list.ToArray();
        }
    }
    public record DefaultPermission(string Description, string Action, string Resource)
    {
        public string Name => NameFor(Action, Resource);
        public static string NameFor(string action, string resource) => $"Permissions.{resource}.{action}";
    }
}
