using System.Reflection;

namespace ItemsAPI.Helpers
{
    /// <summary>
    /// Utility methods related to reflection.
    /// </summary>
    public static class ReflectionTools
    {
        /// <summary>
        /// Allow access to any field or property (even private) of an object.
        /// </summary>
        /// <param name="instance">The object to inspect.</param>
        /// <param name="name">The name of the field or property.</param>
        /// <returns>The content of the field or property.</returns>
        /// <exception cref="Exception">Thrown if field or property can't be found.</exception>
        public static object GetFieldOrProperty(object instance, string name)
        {
            const BindingFlags flags =
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

            Type type = instance.GetType();

            FieldInfo field = type.GetField(name, flags);
            if (field != null)
                return field.GetValue(instance);

            PropertyInfo prop = type.GetProperty(name, flags);
            if (prop != null)
                return prop.GetValue(instance);

            throw new Exception($"Field/property '{name}' not found on {type.FullName}");
        }

        /// <summary>
        /// Allow access to any field or property (even private) of an object and cast it to a specific type.
        /// </summary>
        /// <typeparam name="T">The type of the field or property.</typeparam>
        /// <param name="instance">The object to inspect.</param>
        /// <param name="name">The name of the field or property.</param>
        /// <returns>The content of the field or property.</returns>
        /// <exception cref="Exception">Thrown if field or property can't be found.</exception>
        public static T GetFieldOrProperty<T>(object instance, string name)
        {
            return (T)GetFieldOrProperty(instance, name);
        }

        /// <summary>
        /// Assign a value to any field or property (even private) of an object.
        /// </summary>
        /// <param name="instance">The object to inspect.</param>
        /// <param name="name">The name of the field or property.</param>
        /// <param name="value">The value to assign.</param>
        /// <exception cref="Exception">Thrown if field or property can't be found.</exception>
        public static void SetFieldOrProperty(object instance, string name, object value)
        {
            const BindingFlags flags =
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

            Type type = instance.GetType();

            FieldInfo field = type.GetField(name, flags);
            if (field != null)
            {
                field.SetValue(instance, value);
                return;
            }

            PropertyInfo prop = type.GetProperty(name, flags);
            if (prop != null)
            {
                prop.SetValue(instance, value);
                return;
            }

            throw new Exception($"Field/property '{name}' not found on {type.FullName}");
        }
    }
}
