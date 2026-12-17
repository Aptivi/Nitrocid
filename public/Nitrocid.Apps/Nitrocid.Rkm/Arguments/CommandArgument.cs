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

using System.Linq;
using Nitrocid.Base.Languages;
using Terminaux.Shell.Arguments;
using Terminaux.Shell.Arguments.Base;

namespace Nitrocid.Rkm.Arguments
{
    internal class CommandArgument : BaseArgument, IArgument
    {
        public override string Argument =>
            "command";

        public override string HelpDefinition =>
            LanguageTools.GetLocalized("NKS_RKM_ARGUMENTS_COMMAND_DESC");

        public override CommandArgumentInfo[] ArgArgumentInfo =>
            [
                new([
                        new CommandArgumentPart(true, "command", new()
                        {
                            ArgumentDescription = LanguageTools.GetLocalized("NKS_RKM_ARGUMENTS_COMMAND_COMMAND_DESC"),
                            ExactWording = ["shutdown", "reboot", "rebootsafe", "rebootmaintenance", "rebootdebug", "savescr", "exec", "test", "ping", "version", "versioncode", "apiversion", "apiversioncode"]
                        }),
                        new CommandArgumentPart(false, "arguments", new()
                        {
                            ArgumentDescription = LanguageTools.GetLocalized("NKS_RKM_ARGUMENTS_COMMAND_ARGUMENTS_DESC")
                        }),
                    ], false, true)
            ];

        public override void Execute(ArgumentParameters parameters)
        {
            // First word is a command, and the test is a set of arguments
            EntryPoint.command = parameters.ArgumentsList[0];
            EntryPoint.commandArguments = parameters.ArgumentsList.Length > 1 ? string.Join(" ", parameters.ArgumentsList.Skip(1)) : "";
        }
    }
}
