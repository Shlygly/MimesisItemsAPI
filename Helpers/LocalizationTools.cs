namespace ItemsAPI.Helpers
{
    /// <summary>
    /// Utility methods related to localization.
    /// </summary>
    public static class LocalizationTools
    {
        /// <summary>
        /// Returns all the available langage keys (en, fr, etc...) of the game.
        /// </summary>
        /// <returns>An array of localization langage string.</returns>
        public static string[] GetAvailableLocalizationKeys()
        {
            return Enum.GetNames(typeof(L10NManager.Language));
        }
    }
}
