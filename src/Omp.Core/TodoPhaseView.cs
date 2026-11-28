using System;
using System.Collections.Generic;

namespace Omp.Core;

/// <summary>
/// Represents a read-only view of a todo phase, including its name and the associated collection of tasks.
/// </summary>
public sealed class TodoPhaseView
{
    public string Name { get; set; } = "";

    public IReadOnlyList<TodoTaskView> Tasks { get; set; } = Array.Empty<TodoTaskView>();
}
