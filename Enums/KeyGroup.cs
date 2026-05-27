namespace ItemsAPI.Enums
{
#pragma warning disable CS1591
    /// <summary>
    /// KeyGroup categories for items.
    /// </summary>
    public enum KeyGroup
    {
        None,
        Small,
        Medium,
        Large
    }

    public static class KeyGroupExtensions
    {
        /// <summary>
        /// Retrieve the associated string value for key groups.
        /// </summary>
        /// <param name="keyGroup">The key group</param>
        /// <returns>The string value</returns>
        public static string ToGameString(this KeyGroup keyGroup)
        {
            return keyGroup switch
            {
                KeyGroup.None => "",
                KeyGroup.Small => "small",
                KeyGroup.Medium => "medium",
                KeyGroup.Large => "large",
                _ => "",
            };
        }
    }
#pragma warning restore CS1591
}
