//
// Nitrocid  Copyright (C) 2018-2026  Aptivi
//
// This file is part of Nitrocid
//
// Nitrocid is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
//
// Nitrocid is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY, without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
//
// You should have received a copy of the GNU General Public License
// along with this program.  If not, see <https://www.gnu.org/licenses/>.
//

#if NKS_EXTENSIONS
using System.Collections.Generic;
using System.Linq;
using Nitrocid.Base.Kernel.Extensions;
using Nitrocid.Base.Languages;
using Terminaux.Base;
using Terminaux.Shell.Commands;
using Terminaux.Shell.Shells;
using Terminaux.Themes.Colors;
using Terminaux.Writer.ConsoleWriters;

namespace Nitrocid.Base.Shell.Shells.Debug.Commands
{
    /// <summary>
    /// You can list all the available addons
    /// </summary>
    /// <remarks>
    /// This command lets you list all the available addons that Nitrocid registered.
    /// </remarks>
    class LsAddonsCommand : BaseCommand, ICommand
    {
        public override string Command => 
            "lsaddons";

        public override string HelpDefinition => 
            LanguageTools.GetLocalized("NKS_SHELL_SHELLS_DEBUG_COMMAND_LSADDONS_DESC");

        public override CommandFlags Flags =>
            CommandFlags.Wrappable | CommandFlags.RedirectionSupported;

        public override int Execute(IShell? shell, CommandParameters parameters, ref string variableValue)
        {
            SeparatorWriterColor.WriteSeparatorColor(LanguageTools.GetLocalized("NKS_SHELL_SHELLS_DEBUG_LSADDONS_TITLE"), ThemeColorsTools.GetColor(ThemeColorType.ListTitle));

            // List all the available addons
            var addonNames = AddonTools.ListAddons().Select((addon) => addon.AddonName);
            if (ConsoleWrapper.IsDumb)
                ListWriterColor.WriteListPlain(addonNames);
            else
                ListWriterColor.WriteList(addonNames);
            return 0;
        }
    }
}
#endif
