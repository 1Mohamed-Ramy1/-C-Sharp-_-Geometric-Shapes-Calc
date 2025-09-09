```Drive

https://drive.google.com/drive/folders/1eRjs_fPAWjSRrhSuKzW93xzUJ1ITmnjD?usp=sharing

```

### **`Presentation Summary:`**

_**Title: Advanced Calculator: Basic and Complex Mathematical Operations**_

_**Objective:**_

_**To create a versatile calculator that handles both basic arithmetic and complex operations through an intuitive user interface.**_

_**Details:**_

- _**Key Features:**_
    - _**Basic arithmetic operations (addition, subtraction, multiplication, division, square root)**_
    - _**Advanced mathematical functions (exponents, logarithms, trigonometry, factorials)**_
    - _**Interactive mode for real-time expression evaluation**_
    - _**Operation history tracking**_
    - _**Comprehensive input validation**_
- _**Distinctive Parts:**_
    - _**Intuitive text-based user interface**_
    - _**Robust handling of complex mathematical operations**_
    - _**Efficient expression processing using infix-to-postfix conversion**_
    - _**Convenient operation history system**_

_**Conclusion:**_

_**This versatile calculator delivers reliable mathematical computations with built-in safety features. Its modular design allows for seamless integration of additional mathematical functions.**_

# **`🧠 Program Concept in Brief:`**

_**The program offers geometric calculation tools for finding the area and perimeter of various shapes (square, triangle, circle, etc.). It features a built-in calculator and maintains a history of all user operations. Through an engaging console interface, the program aims to make geometric calculations simple and interactive.**_

**EX:**

_**"I’m going to execute the code now and check the results⇒"**_

![image.png](attachment:a1079933-986c-4cb2-99d5-ed6055a235fd:image.png)

- _**"The code has been executed successfully, and this is the result⇒"**_

![image.png](attachment:3cc0367a-31d3-4f54-b921-2a85f7465322:image.png)

**……………………………………………………………………………………………………………………**

## `🧱 **Core Structure of the Code:**`

```csharp
static List<string> history = new List<string>();
```

_**This is used to store all the operations performed by the user so they can be reviewed later.**_

_**Inside the `Main()` method, we have:**_

- _**The main user interface.**_
    
- _**A selection menu with:**_
    
    - _**Geometric Shapes – To calculate properties of shapes:**_
    
    ![image.png](attachment:904941ff-8ee2-4185-abb0-2ab2c1859cb1:image.png)
    
    - _**Calculator – A calculator (covered in the next section):**_
    
    ![image.png](attachment:9b509783-14ca-425d-8c88-7ce56a7ed045:image.png)
    
    - _**History – To display past operations:**_
    
    ![image.png](attachment:3585ae39-1086-45fb-9fab-e5ac5a8379b1:image.png)
    
    ![image.png](attachment:11a762a2-2a4a-49b5-b2bc-d672eeace41e:image.png)
    
    - _**AND… Exit – To exit the program("I don't need an in-depth explanation for such a trivial topic”).**_

## `🖥️ **Interface Design:**`

_**he program uses `Console.ForegroundColor` to color the options, making the interface more lively and easy to read.**_

_**A `switch(choice)` structure checks what the user selected and directs them to the appropriate function.**_

**`🟪 Geometric Shapes:`**

_**This is the first feature executed if the user selects option 1. It includes various geometric shapes (from square to pyramid). Each shape has a dedicated function.**_

_**For each shape, the user can choose between calculating the area or perimeter, after which the program will prompt the user to enter the necessary dimensions, compute the result, and store the operation in the history.**_

**`🧮 Quick Example:`**

_**If the user selects a square → they choose "Area" or "Perimeter" → enter the side length → the result appears → the operation is stored in history.**_

**✅ Key Features So Far:**

- _**Excellent interaction with the user.**_
    
- _**Distinctive use of colors in the console interface.**_
    
    **_Storing history, which enhances the user experience._
    
    `=================================================`**
    
    ### **`Advanced Interactive Calculator`**
    
    _**This console-based calculator features a text interface that enables users to perform mathematical operations across three modes:**_
    
    1. **`*Normal Mode:*`**
        - _**Basic arithmetic operations (addition, subtraction, multiplication, division)**_
        - _**Square root calculations (√x)**_
        - _**Calculation history tracking**_
    2. **`*Advanced Mode:*`**
        - _**Complex operations including exponents (x^y), logarithms, trigonometric functions (sin, cos, tan), and factorials**_
    3. **`*Interactive Mode:*`**
        - _**Direct input of mathematical expressions (e.g., (2 + 3) * (5 ^ 2)), with automatic conversion to postfix notation for evaluation**_
    
    **`*Libraries Used:*`**
    
    - **`*System`: Handles console input/output and result display***
    - **`*System.Collections.Generic`: Provides `List` and `Stack` data structures for expression processing***
    - **`*System.Globalization`: Ensures precise numeric input formatting***
    - **_Modular design: Each shape has its own independent function._
    
    `Distinctive Parts of the Code:`**
    
    - _**Input Validation:The program uses functions like `GetValidDouble()` and `GetValidInt()` to ensure users enter valid values, preventing errors.**_
    - _**Interactive Mode:A key feature is the interactive mode (`InteractiveCalculatorMode`) that processes mathematical expressions like `(2 + 3) * (5 ^ 2)` using postfix conversion and stack-based evaluation.**_
    - _**Advanced Operations:The code supports sophisticated mathematical functions including:**_
        - _**Square roots (`sqrt`)**_
        - _**Trigonometric functions (sin, cos, tan) in radians**_
        - _**Logarithms with custom bases**_
        - _**Exponential calculations (x^y)**_
        - _**Factorial computations via recursive `Factorial()` function**_
    - _**History Log:All calculations are stored in the `history` list for easy reference.**_
    - _**Input Validation:The program validates all user inputs and displays clear error messages—for instance, when attempting to calculate the square root of a negative number or the logarithm of a non-positive number.**_
    - _**Complex Expression Complex Expression Processing:Using stack-based infix-to-postfix conversion, the program efficiently processes complex mathematical expressions, including nested operations with square roots and exponents.:Using stack-based infix-to-postfix conversion, the program efficiently processes complex mathematical expressions, including nested operations with square roots and exponents.**_
