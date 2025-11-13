# QUICK START GUIDE

## C# Interview Practice Solutions

This project contains C# implementations of popular LeetCode problems.

## Running Solutions

Since C# projects can only have one entry point, the solutions are designed to run through the main Program.cs file.

### Method 1: Run the Default Menu
```bash
cd InterviewPractice
dotnet run
```

### Method 2: Use the Run Script
```bash
./run.sh          # Shows menu and runs TwoSum example
./run.sh build    # Build the project
```

### Method 3: Modify Program.cs
Edit `Program.cs` to uncomment the solution you want to run:

```csharp
// Example: Running TwoSum
InterviewPractice.Arrays.TwoSum.Main(new string[] { });

// Or run BinarySearch
// InterviewPractice.Searching.BinarySearch.Main(new string[] { });
```

### Method 4: Run Individual Solutions (Advanced)
To run individual solution files with their own Main methods:

```bash
# Compile and run a single file
csc Arrays/TwoSum.cs Utils/ListNode.cs -out:TwoSum.exe && ./TwoSum.exe

# Or use dotnet script (requires dotnet-script tool)
dotnet script Arrays/TwoSum.cs
```

## Available Solutions

- **Arrays**: TwoSum, RemoveDuplicates
- **DP**: ClimbingStairs
- **LinkedLists**: ReverseLinkedList
- **Searching**: BinarySearch
- **Strings**: ValidPalindrome
- **Trees**: MaxDepthBinaryTree

## Testing Individual Solutions

Each solution file has a `Main` method commented out or can be called from Program.cs. To test a specific solution:

1. Open `Program.cs`
2. Replace or add the solution call in Main:
   ```csharp
   InterviewPractice.Arrays.TwoSum.Main(new string[] { });
   ```
3. Run `dotnet run`

Happy Coding! 🚀

