# Brainfxxk(BF) Interpreter for VB.NET WinForms

![](screenshot.png)

## Project Overview
This project is yet another Brainfxxk interpreter shipped to the GitHub programming community. The name of such an infamous esoteric programming language is often shortened as BF for some indescribable reasons.

Writing an interpreter for the BF language is relatively simple, and therefore hundreds of developers in the programming community have joined this trend. This variant of the BF interpreter is designed for VB.NET WinForms, allowing you to run BF programs in a Windows environment, even though it doesn't support ANSI escape sequences in the output.

## BF Language Overview
> _Brainfxxk, a minimal esoteric programming language designed to make your brain hurt. It's Turing complete but not designed to build actual software. It's more like a work of art that challenges the status quo._
>
> -- from Fireship's video "Brainfxxk in 100 seconds"

BF's Turing completeness makes it possible to simulate any algorithm that can be computed by a Turing machine. The language itself is created in 1993 by Urban Müller, and has only eight commands:
- `>`: Move the data pointer to the right.
- `<`: Move the data pointer to the left.
- `+`: Increment the byte at the data pointer.
- `-`: Decrement the byte at the data pointer.
- `.`: Output the byte at the data pointer.
- `,`: Input a byte and store it in the byte at the data pointer.
- `[`: If the byte at the data pointer is zero, jump to the command after the matching `]`.
- `]`: If the byte at the data pointer is non-zero, jump back to the command after the matching `[`.

For example, the following BF program outputs "Hello world!":
```bf
-[------->+<]>-.-[->+++++<]>++.+++++++..+++.[--->+<]>-----.--[->++++<]>-.--------.+++.------.--------.-[--->+<]>.
```

# How to Use
1. Clone the repository to your local machine:
``` bash
git clone https://github.com/Pac-Dessert1436/Brainfxxk-Interpreter-VB.git
cd Brainfxxk-Interpreter-VB
```
2. Open the solution in Visual Studio 2022 (or Visual Studio Code).
3. Build the project and then run the application:
``` bash
dotnet build
dotnet run
```
4. Type the BF program in the input field. Click the "Run" button when done.
5. The output will be displayed in the output field.

# License
The project is licensed under the MIT License. See the [LICENSE](LICENSE) file for more details.