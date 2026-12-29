using DiGi.EPW.Classes;
using System;

namespace DiGi.EPW
{
    public static partial class Query
    {
        /// <summary>
        /// Determines whether the licence of a weather file allows passing the file on to others. An unknown source is refused.
        /// <para>IMGW files come from ministry data published under CC0 1.0. IWEC files of ASHRAE may be used for calculations but not redistributed. The record is <c>Licences - Data and Software.md</c> §2 of DiGi.Maintenance.</para>
        /// </summary>
        /// <param name="ePWFile">The weather file.</param>
        /// <returns>True when the header of the file names the source IMGW; otherwise, false.</returns>
        public static bool IsRedistributable(this EPWFile? ePWFile)
        {
            return IsRedistributable(ePWFile?.Location);
        }

        /// <summary>
        /// Determines from the location header of a weather file whether its licence allows passing the file on to others, so a caller can ask without reading the whole file. An unknown source is refused.
        /// </summary>
        /// <param name="location">The location header of the weather file.</param>
        /// <returns>True when the header names the source IMGW; otherwise, false.</returns>
        public static bool IsRedistributable(this Location? location)
        {
            const string source = "IMGW";

            return string.Equals(location?.Source?.Trim(), source, StringComparison.OrdinalIgnoreCase);
        }
    }
}
