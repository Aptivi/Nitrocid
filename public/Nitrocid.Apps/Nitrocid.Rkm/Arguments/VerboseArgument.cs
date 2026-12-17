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

using Aptivestigate.Logging;
using Aptivestigate.Serilog;
using Nitrocid.Base.Languages;
using Serilog;
using Terminaux.Base;
using Terminaux.Shell.Arguments.Base;

namespace Nitrocid.Rkm.Arguments
{
    internal class VerboseArgument : BaseArgument, IArgument
    {
        public override string Argument =>
            "verbose";

        public override string HelpDefinition =>
            LanguageTools.GetLocalized("NKS_RKM_ARGUMENTS_VERBOSE_DESC");

        public override void Execute(ArgumentParameters parameters)
        {
            ConsoleLogger.AbstractLogger = new SerilogLogger(new LoggerConfiguration().MinimumLevel.Debug().WriteTo.File(LogTools.GenerateLogFilePath(out _)));
            ConsoleLogger.EnableLogging = true;
            EntryPoint.abstractLogger = ConsoleLogger.AbstractLogger;
            EntryPoint.verbose = true;
        }
    }
}
