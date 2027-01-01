using Unity.Localization;
using UnityEngine;

namespace BidrumStar
{
    /// <summary>
    /// Gets the texts of the selected language, for the texts set by code. The others use LocalizeStringEvent.
    /// Edit Assets/Localization/Texts (Window > Localization > Resource Tables) to add or translate a text.
    /// </summary>
    public static class Texts
    {
        private const string TableName = "Texts";

        /// <param name="key">The key in the table.</param>
        /// <param name="arguments">The values of {0}, {1}, ... in the text. The text should be a Smart String.</param>
        public static string Get(string key, params object[] arguments)
        {
            var text = LocalizationSettings.HasSettings
                ? LocalizationSettings.ResourceDatabase.GetLocalizedString(TableName, key, null, arguments, true, null)
                : null;
            if (text == null)
            {
                Debug.LogError($"There's no text: {key}");
                return key;
            }

            return text;
        }
    }
}
