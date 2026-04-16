public enum NodeType
{
    Walkable,     // Normal path
    Wall,         // Blocked
    Door,         // Dynamic (can open/close)
    Trap,         // Dynamic (penalty)
    Key,          // Collectible
    Checkpoint,   // Save / progress point
    Exit          // Goal
}
