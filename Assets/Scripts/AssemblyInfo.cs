using System.Runtime.CompilerServices;

/*
GameData's test helpers are "internal", which normally hides them from other assemblies.
This line makes them visible to the PlayMode test assembly, PhisGo.Tests.PlayMode.
The name must match the "name" in that assembly's .asmdef file.
*/
[assembly: InternalsVisibleTo("PhisGo.Tests.PlayMode")]
