namespace FSharpx.Collections.Experimental.Tests

open Expecto

module RunTests =

    [<EntryPoint>]
    let main args =
        Tests.runTestsInAssemblyWithCLIArgs [] args
