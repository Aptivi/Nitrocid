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

using Terminaux.Shell.Arguments.Base;
using Terminaux.Writer.ConsoleWriters;
using System.Diagnostics;
using Nitrocid.Base.Languages;

namespace Nitrocid.Base.Arguments.CommandLineArguments
{
    class AttachArgument : BaseArgument, IArgument
    {
        public override string Argument =>
            "attach";

        public override string HelpDefinition =>
            LanguageTools.GetLocalized("NKS_ARGUMENTS_ARGUMENT_ATTACH_DESC");

        public override void Execute(ArgumentParameters parameters)
        {
            TextWriterColor.Write(LanguageTools.GetLocalized("NKS_ARGUMENTS_DEBUG_WAITING"));
            if (!Debugger.Launch())
                TextWriterColor.Write(LanguageTools.GetLocalized("NKS_ARGUMENTS_DEBUG_FAILED"));
        }

        public override void HelpHelper() =>
            TextWriterColor.Write(LanguageTools.GetLocalized("NKS_ARGUMENTS_ARGUMENT_DEBUG_HELPER"));
    }
}
