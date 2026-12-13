Public Class frmLessonViewer

    ' Form1 sets this before showing the viewer so we know which lesson to load
    Public LessonName As String

    Private currentPage As Integer = 0

    Private pageTitles As String()
    Private pageContents As String()

    Private Sub frmLessonViewer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = LessonName
        LoadLesson()
        ShowPage()
    End Sub

    Private Sub LoadLesson()

        Select Case LessonName

            Case "Orientation"

                pageTitles = {
                    "Welcome to the Swamp!",
                    "How to Use the Lesson Viewer",
                    "Lessons Covered"
                }

                pageContents = {
                    "Welcome to PF101 - Object Oriented Programming. Grab an onion, because we are going through the layers one lesson at a time." &
                    vbCrLf & vbCrLf &
                    "This application contains the lessons for the course. Use the Lessons menu at the top of the main window to choose a topic.",
                    "Each lesson is shown one page at a time." &
                    vbCrLf & vbCrLf &
                    "Use the Previous and Next buttons to move between pages, and the Back button to return to the main window.",
                    "The lessons in this application are:" &
                    vbCrLf & vbCrLf &
                    "Week 2 - Introduction to Object Oriented Programming" & vbCrLf &
                    "Week 3 - Getting Started with Microsoft Visual Basic.NET" & vbCrLf &
                    "Week 4 - Planning Applications and Designing Interfaces" & vbCrLf &
                    "Week 5 - Data Handling" & vbCrLf &
                    "Week 6 - The Selection and Repetition Structure" & vbCrLf &
                    "Week 7 - Arrays" & vbCrLf &
                    "Week 8 - Working with Controls and Properties"
                }

            Case "Classes and Objects"

                pageTitles = {
                    "Object-Oriented Programming",
                    "Classes and Objects",
                    "Example: Person Class"
                }

                pageContents = {
                    "Visual Basic provides full support for object-oriented programming (OOP), including encapsulation, inheritance, and polymorphism." &
                    vbCrLf & vbCrLf &
                    "OOP makes code more organized, reusable, and maintainable. It enables modular design and helps in building larger applications more efficiently.",
                    "The terms class and object are sometimes used interchangeably, but classes describe the type of objects, while objects are usable instances of classes." &
                    vbCrLf & vbCrLf &
                    "The act of creating an object is called instantiation." &
                    vbCrLf & vbCrLf &
                    "Using the blueprint analogy, a class is a blueprint, and an object is a building made from that blueprint.",
                    "This class describes a person. The Dim statement then creates (instantiates) a Person object and sets its data." &
                    vbCrLf & vbCrLf &
                    "Public Class Person" & vbCrLf &
                    "    Public Name As String" & vbCrLf &
                    "    Public Age As Integer" & vbCrLf &
                    "End Class" &
                    vbCrLf & vbCrLf &
                    "Dim p As New Person()" & vbCrLf &
                    "p.Name = ""Alice""" & vbCrLf &
                    "p.Age = 30"
                }

            Case "Inheritance"

                pageTitles = {
                    "What is Inheritance?",
                    "Key Points About Inheritance",
                    "Example: Animal and Dog"
                }

                pageContents = {
                    "Inheritance is a core concept in OOP that allows a class (called a subclass or derived class) to inherit properties and behaviors (methods) from another class (called a superclass or base class)." &
                    vbCrLf & vbCrLf &
                    "This mechanism promotes code reuse and establishes a hierarchical relationship between classes.",
                    "Reusability: Subclasses can reuse code from the superclass, reducing redundancy." & vbCrLf &
                    "Extensibility: Subclasses can add new attributes or methods or override existing ones." & vbCrLf &
                    "Hierarchical Structure: It models real-world relationships, such as a Car class inheriting from a Vehicle class." &
                    vbCrLf & vbCrLf &
                    "For example, if a superclass Animal has methods like Eat and Sleep, a subclass Dog can inherit these methods and also have additional behaviors like Bark.",
                    "Public Class Animal" & vbCrLf &
                    "    Public Overridable Sub Speak()" & vbCrLf &
                    "        Console.WriteLine(""Animal speaks"")" & vbCrLf &
                    "    End Sub" & vbCrLf &
                    "End Class" & vbCrLf &
                    "" & vbCrLf &
                    "Public Class Dog" & vbCrLf &
                    "    Inherits Animal" & vbCrLf &
                    "    Public Overrides Sub Speak()" & vbCrLf &
                    "        Console.WriteLine(""Dog barks"")" & vbCrLf &
                    "    End Sub" & vbCrLf &
                    "End Class"
                }

            Case "Polymorphism"

                pageTitles = {
                    "What is Polymorphism?",
                    "Example"
                }

                pageContents = {
                    "Polymorphism allows objects of different classes to be treated as instances of a common superclass. A single interface can represent different underlying behaviors." &
                    vbCrLf & vbCrLf &
                    "It can be achieved through method overriding, where a subclass provides its own implementation of a method defined in its superclass, or through method overloading, where multiple methods share the same name but differ in parameters." &
                    vbCrLf & vbCrLf &
                    "It is essential for designing systems that are modular, maintainable, and scalable.",
                    "An Animal variable can hold a Dog object. The Dog version of Speak runs." &
                    vbCrLf & vbCrLf &
                    "Dim a As Animal = New Dog()" & vbCrLf &
                    "a.Speak()  ' Outputs: Dog barks"
                }

            Case "Interfaces"

                pageTitles = {
                    "What is an Interface?",
                    "Example: IPrintable"
                }

                pageContents = {
                    "An interface defines a contract that classes can implement. It specifies a set of methods, properties, events, or indexers that implementing classes must provide, without providing the actual implementation itself." &
                    vbCrLf & vbCrLf &
                    "This allows a form of abstraction and promotes loose coupling in your code.",
                    "Public Interface IPrintable" & vbCrLf &
                    "    Sub Print()" & vbCrLf &
                    "End Interface" & vbCrLf &
                    "" & vbCrLf &
                    "Public Class Document" & vbCrLf &
                    "    Implements IPrintable" & vbCrLf &
                    "    Public Sub Print() Implements IPrintable.Print" & vbCrLf &
                    "        Console.WriteLine(""Printing Document..."")" & vbCrLf &
                    "    End Sub" & vbCrLf &
                    "End Class"
                }

            Case "Computer Programming"

                pageTitles = {
                    "What is Computer Programming?"
                }

                pageContents = {
                    "Computers can only follow instructions." &
                    vbCrLf & vbCrLf &
                    "A computer program is a set of instructions on how to solve a problem or perform a task." &
                    vbCrLf & vbCrLf &
                    "Computer programming is the process of developing and implementing various sets of instructions to enable a computer to do a certain task. These instructions are considered computer programs and help the computer to operate smoothly."
                }

            Case "Programming Languages"

                pageTitles = {
                    "Programming Languages"
                }

                pageContents = {
                    "The steps in an algorithm must be stated in a form the computer understands." & vbCrLf &
                    "The CPU processes a series of 1s and 0s called machine language instructions." & vbCrLf &
                    "This is a tedious and difficult format for people." &
                    vbCrLf & vbCrLf &
                    "Programming languages allow us to use words instead of numbers." &
                    vbCrLf & vbCrLf &
                    "Special software called a compiler converts the programming language statements to machine language instructions."
                }

            Case "What is a Program Made Of?"

                pageTitles = {
                    "Keywords, Operators, and Variables"
                }

                pageContents = {
                    "Keywords (Reserved Words) are words with special meaning that make up a high-level programming language. They cannot be used for any other purpose." &
                    vbCrLf & vbCrLf &
                    "Operators are special symbols that perform various operations on data." &
                    vbCrLf & vbCrLf &
                    "Variables are used to store data in memory and are named by the programmer."
                }

            Case "Syntax and Statements"

                pageTitles = {
                    "Syntax and Statements"
                }

                pageContents = {
                    "Syntax is a set of rules. It is similar to the syntax of a spoken language such as English, but it must be strictly followed. If even a single syntax error appears in a program, it will not compile or execute." &
                    vbCrLf & vbCrLf &
                    "Statements are instructions made up of keywords, variables, and operators. They are called source code, or simply code."
                }

            Case "Procedures and Comments"

                pageTitles = {
                    "Procedures and Comments"
                }

                pageContents = {
                    "A procedure is a set of programming statements that perform a specific task." &
                    vbCrLf & vbCrLf &
                    "Comments (remarks) are ignored when the program runs. They help the human reader understand the purpose of programming statements. In Visual Basic, any statement that begins with an apostrophe (') is a comment." &
                    vbCrLf & vbCrLf &
                    "' This is a comment" & vbCrLf &
                    "MessageBox.Show(""Hello"")"
                }

            Case "Translation of Programming Languages"

                pageTitles = {
                    "Translation of Programming Languages"
                }

                pageContents = {
                    "A translator, or programming language processor, is a computer program that translates a program written in a given programming language into a functionally equivalent program in another computer language (the target language)." &
                    vbCrLf & vbCrLf &
                    "The translation is done without losing the functional or logical structure of the original code."
                }

            Case "Exploring the IDE"

                pageTitles = {
                    "Introduction to the IDE",
                    "Menu Bar and Standard Toolbar",
                    "Toolbox",
                    "Solution Explorer",
                    "Properties Window and Form Designer",
                    "Output, Error List, and Command Window",
                    "Managing IDE Windows",
                    "Starting a New Project",
                    "Console Application"
                }

                pageContents = {
                    "An Integrated Development Environment (IDE) provides tools for developing software." &
                    vbCrLf & vbCrLf &
                    "Visual Studio allows developers to write code, design forms, run applications, and find errors.",
                    "The Menu Bar contains commands grouped into menus such as File, Edit, View, Build, and Debug." &
                    vbCrLf & vbCrLf &
                    "The Standard Toolbar provides shortcuts to common commands, such as saving files and starting a project.",
                    "The Toolbox contains controls that you can add to a Windows Form." &
                    vbCrLf & vbCrLf &
                    "Examples include Labels, Buttons, TextBoxes, CheckBoxes, and ComboBoxes." &
                    vbCrLf & vbCrLf &
                    "Drag a control from the Toolbox onto the Form Designer to use it.",
                    "Solution Explorer displays the files and items in your project." &
                    vbCrLf & vbCrLf &
                    "You can use it to open forms, view code files, and organize project items.",
                    "The Properties Window displays the properties of the selected form or control." &
                    vbCrLf & vbCrLf &
                    "You can change properties such as Name, Text, Size, Font, and BackColor." &
                    vbCrLf & vbCrLf &
                    "The Form Designer lets you visually arrange controls on a Windows Form.",
                    "The Output window displays messages produced by Visual Studio during operations such as building a project." &
                    vbCrLf & vbCrLf &
                    "The Error List shows reported errors and warnings that can help you troubleshoot your application." &
                    vbCrLf & vbCrLf &
                    "The Command window can execute supported Visual Studio commands.",
                    "IDE windows can be docked, meaning they are attached to a position in the Visual Studio workspace." &
                    vbCrLf & vbCrLf &
                    "Floating windows can be moved independently." &
                    vbCrLf & vbCrLf &
                    "Auto Hide allows certain tool windows to collapse to the edge of the workspace. ToolTips display brief information when you hover over supported items.",
                    "To create a new project, select File > New > Project." &
                    vbCrLf & vbCrLf &
                    "Choose the appropriate project template, such as a Visual Basic Windows Forms App or Console App." &
                    vbCrLf & vbCrLf &
                    "Enter a project name, choose a location, and follow the prompts to create the project." &
                    vbCrLf & vbCrLf &
                    "The exact template names may vary depending on your Visual Studio version.",
                    "A Console Application displays text in a console window instead of using a graphical Windows Form." &
                    vbCrLf & vbCrLf &
                    "To create one, start a new project and select a Visual Basic Console App template." &
                    vbCrLf & vbCrLf &
                    "For example, this statement displays a message:" &
                    vbCrLf & vbCrLf &
                    "Console.WriteLine(""Hello, World!"")" &
                    vbCrLf & vbCrLf &
                    "Run the project to see the output in the console."
                }

            Case "VB.NET Basic Controls"

                pageTitles = {
                    "VB.NET Basic Controls",
                    "Control Properties",
                    "Control Methods",
                    "Control Events"
                }

                pageContents = {
                    "An object is a user interface element you create on a Visual Basic form by using a Toolbox control. In fact, the form itself is an object." &
                    vbCrLf & vbCrLf &
                    "Every Visual Basic control consists of three important elements:" &
                    vbCrLf & vbCrLf &
                    "Properties - describe the object" & vbCrLf &
                    "Methods - cause an object to do something" & vbCrLf &
                    "Events - what happens when an object does something",
                    "All Visual Basic objects can be moved, resized, or customized by setting their properties. A property is a value or characteristic held by an object, such as Text or ForeColor." &
                    vbCrLf & vbCrLf &
                    "Properties can be set at design time using the Properties window, or at run time using statements in the code." &
                    vbCrLf & vbCrLf &
                    "Object.Property = Value" & vbCrLf &
                    "lblTitle.Text = ""Welcome""" &
                    vbCrLf & vbCrLf &
                    "Object is the name of the object you are customizing, Property is the characteristic you want to change, and Value is the new property setting.",
                    "A method is a procedure created as a member of a class. Methods cause an object to do something and are used to access or manipulate the characteristics of an object or a variable." &
                    vbCrLf & vbCrLf &
                    "If you use a control from the Toolbox, you can call any of its public methods. If none of the existing methods can do what you need, you can add a method to a class." &
                    vbCrLf & vbCrLf &
                    "For example, MessageBox has a method named Show:" &
                    vbCrLf & vbCrLf &
                    "MessageBox.Show(""Hello, World"")",
                    "An event is a signal that informs an application that something important has occurred. For example, when a user clicks a control on a form, the form can raise a Click event and call a procedure that handles it." &
                    vbCrLf & vbCrLf &
                    "Events associated with a form include Click, DoubleClick, Close, Load, and Resize."
                }

            Case "Form Load Event"

                pageTitles = {
                    "Form Load Event",
                    "Handles MyBase.Load"
                }

                pageContents = {
                    "This is the default structure of a form Load event handler. Double-click the form in the Form Designer to create it." &
                    vbCrLf & vbCrLf &
                    "Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load" & vbCrLf &
                    "" & vbCrLf &
                    "End Sub",
                    "Handles MyBase.Load means that the Form1_Load procedure handles the Load event." &
                    vbCrLf & vbCrLf &
                    "If you want to initialize some variables or properties, keep that code inside the Form1_Load procedure." &
                    vbCrLf & vbCrLf &
                    "The name of the event handler is Form1_Load by default, but you can change it to follow your own naming convention."
                }

            Case "Common Windows Forms Controls"

                pageTitles = {
                    "Common Controls",
                    "Form Appearance",
                    "Form Properties"
                }

                pageContents = {
                    "The control classes are defined in the System.Windows.Forms namespace. Commonly used controls are:" &
                    vbCrLf & vbCrLf &
                    "Form - the container for all the controls" & vbCrLf &
                    "TextBox - a Windows text box" & vbCrLf &
                    "Label - a standard Windows label" & vbCrLf &
                    "Button - a Windows button" & vbCrLf &
                    "ListBox - displays a list of items" & vbCrLf &
                    "ComboBox - a Windows combo box" & vbCrLf &
                    "RadioButton - one choice from a group" & vbCrLf &
                    "CheckBox - a Windows check box" & vbCrLf &
                    "PictureBox - displays an image" & vbCrLf &
                    "ProgressBar - a Windows progress bar" & vbCrLf &
                    "ScrollBar - a scroll bar" & vbCrLf &
                    "DateTimePicker - select a date and time",
                    "The look of a form is controlled by its properties. You set them in the Properties window." &
                    vbCrLf & vbCrLf &
                    "Text - the title shown in the title bar" & vbCrLf &
                    "BackColor - the background color" & vbCrLf &
                    "ForeColor - the default text color" & vbCrLf &
                    "Font - the default font of the controls" & vbCrLf &
                    "BackgroundImage - a picture behind the controls" & vbCrLf &
                    "FormBorderStyle - the type of border",
                    "These properties control the size, position, and behavior of a form:" &
                    vbCrLf & vbCrLf &
                    "Name - the name used in code" & vbCrLf &
                    "Size - the width and height" & vbCrLf &
                    "StartPosition - where the form first appears" & vbCrLf &
                    "WindowState - Normal, Minimized, or Maximized" & vbCrLf &
                    "MaximizeBox and MinimizeBox - show or hide the title bar buttons" & vbCrLf &
                    "ControlBox - show or hide the whole set of title bar buttons"
                }

            Case "Tab Index"

                pageTitles = {
                    "Setting the Tab Index Property"
                }

                pageContents = {
                    "A tab index can be any valid integer greater than or equal to zero. Lower numbers are earlier in the tab order." &
                    vbCrLf & vbCrLf &
                    "If more than one control on the same parent has the same tab index, the z-order of the controls determines the order." &
                    vbCrLf & vbCrLf &
                    "For a control to be included in the tab order, its TabStop property must be set to True."
                }

            Case "Anchor"

                pageTitles = {
                    "Anchoring",
                    "Try It: Anchoring"
                }

                pageContents = {
                    "Anchor refers to the position a control keeps relative to the edges of the form. A text box anchored to the left edge of a form stays in the same position as the form is resized." &
                    vbCrLf & vbCrLf &
                    "The default is to anchor a control to the Top and Left edges.",
                    "1. Start a new Windows project." & vbCrLf &
                    "2. Add two text boxes to the form and set the MultiLine property of both to True." & vbCrLf &
                    "3. Change the height of the boxes." & vbCrLf &
                    "4. Click TextBox1 and find the Anchor property in the Properties window." & vbCrLf &
                    "5. Click the arrow to open the drop-down box and choose the edges to anchor to."
                }

            Case "Docking"

                pageTitles = {
                    "Docking",
                    "Try It: Docking"
                }

                pageContents = {
                    "Docking is similar to anchoring, but the control fills a certain area of the form. If you dock a control to the left of the form, it stretches to the height of the form, but its width stays the same." &
                    vbCrLf & vbCrLf &
                    "None" & vbCrLf &
                    "Top" & vbCrLf &
                    "Bottom" & vbCrLf &
                    "Left" & vbCrLf &
                    "Right" & vbCrLf &
                    "Fill - the control fills the whole form",
                    "1. Click one of your text boxes." & vbCrLf &
                    "2. Find the Dock property in the Properties window." & vbCrLf &
                    "3. Click the arrow to open the drop-down box." & vbCrLf &
                    "4. Choose where to dock the control and see how it fills that area of the form."
                }

            Case "Variables"

                pageTitles = {
                    "Variables"
                }

                pageContents = {
                    "Variables:" &
                    vbCrLf & vbCrLf &
                    "Provide a means to store data values that are not stored in files." & vbCrLf &
                    "Support the computation of values in formulas and assignment statements." & vbCrLf &
                    "Represent locations in the computer's memory." & vbCrLf &
                    "Are assigned a unique name for reference when writing code." &
                    vbCrLf & vbCrLf &
                    "The stored value of a variable can change (vary) over time."
                }

            Case "Types of Data"

                pageTitles = {
                    "Types of Data",
                    "Choosing a Data Type"
                }

                pageContents = {
                    "VB provides many data types so programmers can optimize the use of memory. Common ones are:" &
                    vbCrLf & vbCrLf &
                    "String - text (characters)" & vbCrLf &
                    "Integer - whole numbers (4 bytes)" & vbCrLf &
                    "Short - small whole numbers (2 bytes)" & vbCrLf &
                    "Long - large whole numbers (8 bytes)" & vbCrLf &
                    "Single - decimal numbers (4 bytes)" & vbCrLf &
                    "Double - decimal numbers (8 bytes)" & vbCrLf &
                    "Decimal - money and exact decimals (16 bytes)" & vbCrLf &
                    "Boolean - True or False" & vbCrLf &
                    "Char - a single character" & vbCrLf &
                    "Date - a date and time",
                    "Most business applications use String, Decimal, Single, and Integer. Examples:" &
                    vbCrLf & vbCrLf &
                    "Customer Name - String" & vbCrLf &
                    "Customer Number - String (numbers not used in computations)" & vbCrLf &
                    "Balance Due - Decimal (used in calculations)" & vbCrLf &
                    "Quantity in Inventory - Integer or Short" & vbCrLf &
                    "Sales Tax Rate - Single or Decimal"
                }

            Case "Naming Rules for Variables and Constants"

                pageTitles = {
                    "Naming Rules for Variables and Constants"
                }

                pageContents = {
                    "You decide what to name variables and constants, but there are technical rules you must follow:" &
                    vbCrLf & vbCrLf &
                    "Names can include letters, digits, and the underscore, but must begin with a letter." & vbCrLf &
                    "Names cannot contain spaces or periods." & vbCrLf &
                    "Names cannot be VB reserved words such as Dim or Const." & vbCrLf &
                    "Names are not case sensitive: TotalInteger and totalinteger are the same." & vbCrLf &
                    "A name can be very long (the limit is 16,383 characters)."
                }

            Case "Declaring Variables"

                pageTitles = {
                    "Declaring Variables",
                    "Declaring More Than One Variable"
                }

                pageContents = {
                    "Declare local variables with the Dim statement. Declare module-level variables with the Private statement." &
                    vbCrLf & vbCrLf &
                    "The Dim statement needs a name and a data type. An initial value is optional." &
                    vbCrLf & vbCrLf &
                    "Dim StudentNameString As String" & vbCrLf &
                    "Dim CountStudentsInteger As Integer" & vbCrLf &
                    "Dim AccountBalanceDecimal As Decimal = 100D",
                    "You can declare more than one variable in a single Dim statement." &
                    vbCrLf & vbCrLf &
                    "Dim StudentNameString, MajorString As String" & vbCrLf &
                    "Dim SubtotalDecimal, TotalDecimal, TaxAmountDueDecimal As Decimal"
                }

            Case "Constants"

                pageTitles = {
                    "Declaring Constants",
                    "Constant Examples",
                    "Data Type Characters"
                }

                pageContents = {
                    "Declare constants with the Const statement. A constant is stored in memory like a variable, but it cannot change its value during program execution, so it must be given an initial value." &
                    vbCrLf & vbCrLf &
                    "VB has two kinds of constants. Intrinsic constants are predefined in VB, such as Color.Red. Named constants are the ones you define with Const.",
                    "Const SALES_TAX_RATE_SINGLE As Single = 0.0725F" & vbCrLf &
                    "Const BIG_STATE_NAME_STRING As String = ""Alaska""" & vbCrLf &
                    "Const MAX_SIZE_INTEGER As Integer = 4000" &
                    vbCrLf & vbCrLf &
                    "Text constants are placed inside double quotes. Numeric constants do not use quotes. Do not include a comma, dollar sign, or other special characters in a numeric value.",
                    "Append one of these characters to a numeric value to show its data type. Without one, a whole number is assumed to be Integer and a fractional value is assumed to be Double." &
                    vbCrLf & vbCrLf &
                    "Decimal - D - 40.45D" & vbCrLf &
                    "Double - R - 12576.877R" & vbCrLf &
                    "Integer - I - 47852I" & vbCrLf &
                    "Long - L - 9888444222L" & vbCrLf &
                    "Short - S - 2588S" & vbCrLf &
                    "Single - F - 0.0725F"
                }

            Case "Scope of Variables and Constants"

                pageTitles = {
                    "Scope of Variables and Constants",
                    "Module-Level and Local Scope"
                }

                pageContents = {
                    "Scope is the visibility and lifetime of a variable or constant. The lifetime is how long the variable exists. There are four levels of scope:" &
                    vbCrLf & vbCrLf &
                    "Namespace - visible in the entire project (Public Shared)" & vbCrLf &
                    "Module level - visible in every procedure of one form (Private)" & vbCrLf &
                    "Local - declared and used in a single procedure (Dim)" & vbCrLf &
                    "Block - visible only in a small part of a procedure",
                    "A module-level variable is created when the form loads and stays in memory until the form is unloaded. Use it when a value is needed by more than one procedure." &
                    vbCrLf & vbCrLf &
                    "A local variable is created each time the procedure runs and is removed at End Sub. Each time you click the button, a new set of local variables is created."
                }

            Case "Converting Output Data Types"

                pageTitles = {
                    "Converting Output Data Types"
                }

                pageContents = {
                    "To display a number in a TextBox, convert it to a string with the ToString method." &
                    vbCrLf & vbCrLf &
                    "N2 gives two decimal places, C2 gives currency with two decimal places, and N0 gives no decimal places." &
                    vbCrLf & vbCrLf &
                    "SubtotalTextBox.Text = SubtotalDecimal.ToString(""N2"")" & vbCrLf &
                    "SalesTaxTextBox.Text = SalesTaxDecimal.ToString(""C2"")" & vbCrLf &
                    "QuantityTextBox.Text = QuantityInteger.ToString(""N0"")"
                }

            Case "Implicit Conversion"

                pageTitles = {
                    "Implicit Conversion"
                }

                pageContents = {
                    "Implicit conversion is done automatically by VB when going from a narrower to a wider data type (less memory to more memory). No precision is lost, so there is no danger." &
                    vbCrLf & vbCrLf &
                    "In this example, an Integer (4 bytes) is converted to a Double (8 bytes):" &
                    vbCrLf & vbCrLf &
                    "BiggerNumberDouble = SmallerNumberInteger"
                }

            Case "Explicit Conversion"

                pageTitles = {
                    "Explicit Conversion"
                }

                pageContents = {
                    "Explicit conversion, also called casting, converts between numeric data types that do not support implicit conversion." &
                    vbCrLf & vbCrLf &
                    "Use the Convert method to change one numeric type to another. Fractional values are rounded when converted to integer." &
                    vbCrLf & vbCrLf &
                    "Dim intValue As Integer = Convert.ToInt32(dblValue)" & vbCrLf &
                    "Dim decValue As Decimal = Convert.ToDecimal(dblValue)"
                }

            Case "Parse Method"

                pageTitles = {
                    "Parse Method"
                }

                pageContents = {
                    "Use the Parse method to convert a string, such as the text in a TextBox, to a number." &
                    vbCrLf & vbCrLf &
                    "Dim decPrice As Decimal = Decimal.Parse(txtPrice.Text)" & vbCrLf &
                    "Dim intQuantity As Integer = Integer.Parse(txtQuantity.Text)" &
                    vbCrLf & vbCrLf &
                    "Use Convert to change one type of number to another type of number, and Parse to change text to a number."
                }

            Case "Performing Calculations"

                pageTitles = {
                    "Performing Calculations"
                }

                pageContents = {
                    "VB uses a wider data type when a calculation includes unlike data types, or when it parses the value in a TextBox." &
                    vbCrLf & vbCrLf &
                    "This example produces a Decimal result:" &
                    vbCrLf & vbCrLf &
                    "AverageSaleDecimal = TotalSalesDecimal / CountInteger"
                }

            Case "Arithmetic Operators"

                pageTitles = {
                    "Arithmetic Operators",
                    "Exponentiation"
                }

                pageContents = {
                    "The arithmetic operators are the same as in many other programming languages:" &
                    vbCrLf & vbCrLf &
                    "+  Addition" & vbCrLf &
                    "-  Subtraction" & vbCrLf &
                    "*  Multiplication" & vbCrLf &
                    "/  Division" & vbCrLf &
                    "^  Exponentiation" & vbCrLf &
                    "\  Integer Division" & vbCrLf &
                    "Mod  Modulus Division",
                    "Exponentiation raises a number to the specified power. The result is a Double." &
                    vbCrLf & vbCrLf &
                    "ValueSquaredDouble = NumberDecimal ^ 2" & vbCrLf &
                    "ValueCubedDouble = NumberDecimal ^ 3"
                }

            Case "Integer Division"

                pageTitles = {
                    "Integer Division"
                }

                pageContents = {
                    "Integer division divides one integer by another and leaves an integer result. The remainder, if any, is discarded." &
                    vbCrLf & vbCrLf &
                    "If MinutesInteger is 130, this expression returns 2 hours:" &
                    vbCrLf & vbCrLf &
                    "HoursInteger = MinutesInteger \ 60"
                }

            Case "Modulus Division"

                pageTitles = {
                    "Modulus Division"
                }

                pageContents = {
                    "Modulus division returns the remainder of a division operation." &
                    vbCrLf & vbCrLf &
                    "If MinutesInteger is 500, this expression returns 20 minutes. It can be used to calculate the overtime worked in an 8-hour day." &
                    vbCrLf & vbCrLf &
                    "MinutesInteger = MinutesInteger Mod 60"
                }

            Case "Order of Precedence"

                pageTitles = {
                    "Order of Precedence"
                }

                pageContents = {
                    "For expressions that have more than one operation, evaluate in this order:" &
                    vbCrLf & vbCrLf &
                    "(1) Values enclosed inside parentheses" & vbCrLf &
                    "(2) Exponentiation" & vbCrLf &
                    "(3) Multiplication and Division" & vbCrLf &
                    "(4) Integer Division" & vbCrLf &
                    "(5) Modulus Division" & vbCrLf &
                    "(6) Addition and Subtraction"
                }

            Case "Assignment Operators and Formulas"

                pageTitles = {
                    "Assignment Operators and Formulas",
                    "+= and -="
                }

                pageContents = {
                    "The equal sign is the assignment operator. It stores the value of the expression on the right side into the variable on the left side." &
                    vbCrLf & vbCrLf &
                    "ItemValueDecimal = QuantityInteger * PriceDecimal" & vbCrLf &
                    "HoursWorkedSingle = MinutesWorkedSingle / 60F" & vbCrLf &
                    "NetProfitDecimal = GrossSalesDecimal - CostGoodsSoldDecimal",
                    "The plus symbol combined with the equal sign accumulates a value in a variable. These two lines mean the same thing:" &
                    vbCrLf & vbCrLf &
                    "TotalSalesDecimal += SaleAmountDecimal" & vbCrLf &
                    "TotalSalesDecimal = TotalSalesDecimal + SaleAmountDecimal" &
                    vbCrLf & vbCrLf &
                    "The minus symbol combined with the equal sign counts backwards:" &
                    vbCrLf & vbCrLf &
                    "CountInteger -= 1" & vbCrLf &
                    "CountInteger = CountInteger - 1"
                }

            Case "If Statement"

                pageTitles = {
                    "If Statement"
                }

                pageContents = {
                    "An If statement implements branching logic based on a testable condition." &
                    vbCrLf & vbCrLf &
                    "The True branch corresponds to the keyword Then, and the False branch corresponds to the keyword Else. End If closes the statement. You can code any number of statements inside either branch." &
                    vbCrLf & vbCrLf &
                    "If decSales > 50000 Then" & vbCrLf &
                    "    MessageBox.Show(""You've earned a bonus!"")" & vbCrLf &
                    "End If"
                }

            Case "If...Then...ElseIf"

                pageTitles = {
                    "If...Then...ElseIf"
                }

                pageContents = {
                    "The If...Then...ElseIf statement allows an entire series of possible choices. The first true condition is executed." &
                    vbCrLf & vbCrLf &
                    "If it is very cold Then" & vbCrLf &
                    "    Wear a coat" & vbCrLf &
                    "ElseIf it is chilly Then" & vbCrLf &
                    "    Wear a light jacket" & vbCrLf &
                    "ElseIf it is windy Then" & vbCrLf &
                    "    Wear a windbreaker" & vbCrLf &
                    "ElseIf it is hot Then" & vbCrLf &
                    "    Wear no jacket" & vbCrLf &
                    "End If"
                }

            Case "If...Then...Else"

                pageTitles = {
                    "If...Then...Else",
                    "Rules for the Block If"
                }

                pageContents = {
                    "If the expression is True, the statements between Then and Else are executed. If it is False, the statements between Else and End If are executed." &
                    vbCrLf & vbCrLf &
                    "If <condition> Then" & vbCrLf &
                    "    (condition is true - do these actions)" & vbCrLf &
                    "Else" & vbCrLf &
                    "    (condition is false - do these actions)" & vbCrLf &
                    "End If",
                    "A block If statement must always end with End If." & vbCrLf &
                    "The keyword Then must appear on the same line as If." & vbCrLf &
                    "The keywords Else and End If must appear on lines by themselves." & vbCrLf &
                    "The Else branch is optional. Only use it if there is a False branch." & vbCrLf &
                    "Visual Basic automatically indents 4 spaces inside the True and False branches."
                }

            Case "Relational Operators"

                pageTitles = {
                    "Relational Operators"
                }

                pageContents = {
                    "A relational operator determines if a specific relationship exists between two values. Usually a condition is formed using one." &
                    vbCrLf & vbCrLf &
                    ">   Greater than" & vbCrLf &
                    "<   Less than" & vbCrLf &
                    "=   Equal to" & vbCrLf &
                    "<>  Not equal to" & vbCrLf &
                    ">=  Greater than or equal to" & vbCrLf &
                    "<=  Less than or equal to" &
                    vbCrLf & vbCrLf &
                    "Relational operators are binary, meaning they use two operands, for example: length > width."
                }

            Case "Boolean Expressions"

                pageTitles = {
                    "Boolean Expressions",
                    "Boolean Variables as Flags"
                }

                pageContents = {
                    "Relational operators are used in Boolean expressions, which give a True or False result." &
                    vbCrLf & vbCrLf &
                    "Math operators are evaluated before relational operators. Most programmers use parentheses to make the order clear." &
                    vbCrLf & vbCrLf &
                    "If (intX + intY) > (intA - intB) Then" & vbCrLf &
                    "    lblMessage.Text = ""It is true!""" & vbCrLf &
                    "End If" &
                    vbCrLf & vbCrLf &
                    "Either operand may be a function call:" &
                    vbCrLf & vbCrLf &
                    "If CInt(txtInput.Text) < 100 Then" & vbCrLf &
                    "    lblMessage.Text = ""It is true!""" & vbCrLf &
                    "End If",
                    "A flag is a Boolean variable that signals when some condition exists in the program. Since it is already True or False, no = operator is needed." &
                    vbCrLf & vbCrLf &
                    "If blnQuotaMet Then" & vbCrLf &
                    "    lblMessage.Text = ""You have met your sales quota""" & vbCrLf &
                    "End If"
                }

            Case "Nested If Statements"

                pageTitles = {
                    "Nested If Statements"
                }

                pageContents = {
                    "Any type of statement may be used inside Then, Else, or ElseIf, including other If statements. If statements within If statements create a more complex decision structure called a nested If." &
                    vbCrLf & vbCrLf &
                    "If dblSalary > 30000 Then" & vbCrLf &
                    "    If intYearsOnJob > 2 Then" & vbCrLf &
                    "        lblMessage.Text = ""Applicant qualifies.""" & vbCrLf &
                    "    Else" & vbCrLf &
                    "        lblMessage.Text = ""Applicant does not qualify.""" & vbCrLf &
                    "    End If" & vbCrLf &
                    "Else" & vbCrLf &
                    "    If intYearsOnJob > 5 Then" & vbCrLf &
                    "        lblMessage.Text = ""Applicant qualifies.""" & vbCrLf &
                    "    Else" & vbCrLf &
                    "        lblMessage.Text = ""Applicant does not qualify.""" & vbCrLf &
                    "    End If" & vbCrLf &
                    "End If"
                }

            Case "Select Case"

                pageTitles = {
                    "The Select Case Statement",
                    "Select Case General Format",
                    "Select Case Example"
                }

                pageContents = {
                    "Select Case is similar to If...Then...ElseIf. It performs a series of tests and executes the first true condition." &
                    vbCrLf & vbCrLf &
                    "The difference is that a single test expression is listed once, and the possible values are then listed with their statements. Case Else may be included and runs if none of the values match.",
                    "Select Case TestExpression" & vbCrLf &
                    "    Case ExpressionList" & vbCrLf &
                    "        one or more statements" & vbCrLf &
                    "    Case ExpressionList" & vbCrLf &
                    "        one or more statements" & vbCrLf &
                    "    Case Else" & vbCrLf &
                    "        one or more statements" & vbCrLf &
                    "End Select",
                    "Select Case CInt(txtInput.Text)" & vbCrLf &
                    "    Case 1" & vbCrLf &
                    "        MessageBox.Show(""Day 1 is Monday."")" & vbCrLf &
                    "    Case 2" & vbCrLf &
                    "        MessageBox.Show(""Day 2 is Tuesday."")" & vbCrLf &
                    "    Case 3" & vbCrLf &
                    "        MessageBox.Show(""Day 3 is Wednesday."")" & vbCrLf &
                    "    Case Else" & vbCrLf &
                    "        MessageBox.Show(""That value is invalid."")" & vbCrLf &
                    "End Select"
                }

            Case "Logical Operators"

                pageTitles = {
                    "Logical Operators",
                    "Precedence of Logical Operators"
                }

                pageContents = {
                    "Visual Basic provides logical operators that combine multiple Boolean expressions into a compound expression:" &
                    vbCrLf & vbCrLf &
                    "And - both expressions must be true" & vbCrLf &
                    "Or - one or both expressions must be true" & vbCrLf &
                    "Xor - one but not both must be true" & vbCrLf &
                    "Not - reverses True and False",
                    "Logical operators have an order of precedence, from highest to lowest: Not, And, Or, Xor." &
                    vbCrLf & vbCrLf &
                    "In this statement, x < 0 And y > 100 is evaluated first:" &
                    vbCrLf & vbCrLf &
                    "If x < 0 And y > 100 Or z = 50" &
                    vbCrLf & vbCrLf &
                    "If the Or condition must be evaluated first, use parentheses:" &
                    vbCrLf & vbCrLf &
                    "If x < 0 And (y > 100 Or z = 50)"
                }

            Case "And / AndAlso"

                pageTitles = {
                    "The And Operator",
                    "Short-Circuit Evaluation with AndAlso"
                }

                pageContents = {
                    "The And operator combines two expressions into one. Both expressions must be true for the overall expression to be true." &
                    vbCrLf & vbCrLf &
                    "If intTemperature < 20 And intMinutes > 12 Then" & vbCrLf &
                    "    lblMessage.Text = ""The temperature is in the danger zone.""" & vbCrLf &
                    "End If",
                    "With And, if the first expression is false, the whole expression is false. If there is no need to evaluate the second expression, it can be skipped. This is called short-circuit evaluation, and you get it with the AndAlso operator." &
                    vbCrLf & vbCrLf &
                    "If dblX is less than or equal to zero, CheckValue is not called and Expression is False is displayed:" &
                    vbCrLf & vbCrLf &
                    "If dblX > 0 AndAlso CheckValue(dblX) Then" & vbCrLf &
                    "    lblResult.Text = ""Expression is True""" & vbCrLf &
                    "Else" & vbCrLf &
                    "    lblResult.Text = ""Expression is False""" & vbCrLf &
                    "End If"
                }

            Case "Or / OrElse"

                pageTitles = {
                    "The Or Operator",
                    "Short-Circuit Evaluation with OrElse"
                }

                pageContents = {
                    "The Or operator combines two expressions into one. One or both expressions must be true for the overall expression to be true." &
                    vbCrLf & vbCrLf &
                    "If intTemperature < 20 Or intTemperature > 100 Then" & vbCrLf &
                    "    lblMessage.Text = ""The temperature is in the danger zone.""" & vbCrLf &
                    "End If",
                    "With Or, if the first expression is true, the whole expression is true. If there is no need to evaluate the second expression, it can be skipped by using the OrElse operator." &
                    vbCrLf & vbCrLf &
                    "If dblX is equal to zero, CheckValue is not called and the expression is True:" &
                    vbCrLf & vbCrLf &
                    "If dblX = 0 OrElse CheckValue(dblX) Then" & vbCrLf &
                    "    lblResult.Text = ""Expression is True""" & vbCrLf &
                    "End If"
                }

            Case "Xor"

                pageTitles = {
                    "The Xor Operator"
                }

                pageContents = {
                    "Xor stands for exclusive or. One but not both expressions must be true for the overall expression to be true." &
                    vbCrLf & vbCrLf &
                    "If decTotal > 1000 Xor decAverage > 120 Then" & vbCrLf &
                    "    lblMessage.Text = ""You may try again.""" & vbCrLf &
                    "End If"
                }

            Case "Not"

                pageTitles = {
                    "The Not Operator"
                }

                pageContents = {
                    "The Not operator takes a Boolean expression and reverses its logical value. If the expression is true, Not returns False, and if the expression is false, it returns True." &
                    vbCrLf & vbCrLf &
                    "If Not intTemperature > 100 Then" & vbCrLf &
                    "    lblMessage.Text = ""You are below the maximum temperature.""" & vbCrLf &
                    "End If"
                }

            Case "String Comparison"

                pageTitles = {
                    "Comparing Strings",
                    "How Are Strings Compared?",
                    "Testing for No Input"
                }

                pageContents = {
                    "Relational operators can be used to compare strings and string literals." &
                    vbCrLf & vbCrLf &
                    "If strName1 = strName2 Then" & vbCrLf &
                    "    lblMessage.Text = ""Names are the same""" & vbCrLf &
                    "Else" & vbCrLf &
                    "    lblMessage.Text = ""Names are NOT the same""" & vbCrLf &
                    "End If",
                    "Characters are stored as numeric values. Visual Basic uses Unicode, which represents letters, digits, punctuation, and special characters." &
                    vbCrLf & vbCrLf &
                    "Letters are arranged alphabetically, so the numeric value of A is less than the numeric value of B. The characters of each string are compared one by one until a difference is found.",
                    "The predefined constant String.Empty represents an empty string, which has no characters. It is useful for checking whether the user has entered a required value." &
                    vbCrLf & vbCrLf &
                    "If txtInput.Text = String.Empty Then" & vbCrLf &
                    "    lblMessage.Text = ""Please enter a value""" & vbCrLf &
                    "End If"
                }

            Case "String Methods"

                pageTitles = {
                    "ToUpper and ToLower"
                }

                pageContents = {
                    "The ToUpper method changes lowercase letters to uppercase. The ToLower method changes uppercase letters to lowercase. The original string is not changed." &
                    vbCrLf & vbCrLf &
                    "strBigWord = strLittleWord.ToUpper()" & vbCrLf &
                    "strLittleTown = strBigTown.ToLower()"
                }

            Case "IsNumeric"

                pageTitles = {
                    "The IsNumeric Function"
                }

                pageContents = {
                    "IsNumeric accepts a string as an argument and returns True if the string contains a number. Use it to check whether a value contains numeric data." &
                    vbCrLf & vbCrLf &
                    "strNumber = ""576""" & vbCrLf &
                    "If IsNumeric(strNumber)    ' Returns True" & vbCrLf &
                    "" & vbCrLf &
                    "strNumber = ""123abc""" & vbCrLf &
                    "If IsNumeric(strNumber)    ' Returns False"
                }

            Case "String Length"

                pageTitles = {
                    "String Length"
                }

                pageContents = {
                    "The Length property of the String class returns the number of characters in a string." &
                    vbCrLf & vbCrLf &
                    "Dim strName As String = ""Herman""" & vbCrLf &
                    "Dim intNumChars As Integer" & vbCrLf &
                    "intNumChars = strName.Length    ' 6" &
                    vbCrLf & vbCrLf &
                    "You can also find the length of a control's Text property:" &
                    vbCrLf & vbCrLf &
                    "If txtInput.Text.Length > 20 Then" & vbCrLf &
                    "    lblMessage.Text = ""Please enter no more than 20 characters.""" & vbCrLf &
                    "End If"
                }

            Case "Trimming Strings"

                pageTitles = {
                    "Trimming Strings"
                }

                pageContents = {
                    "Three methods remove spaces from strings:" &
                    vbCrLf & vbCrLf &
                    "TrimStart - removes leading spaces" & vbCrLf &
                    "TrimEnd - removes trailing spaces" & vbCrLf &
                    "Trim - removes leading and trailing spaces" &
                    vbCrLf & vbCrLf &
                    "strGreeting = ""    Hello    """ & vbCrLf &
                    "lblMessage1.Text = strGreeting.TrimStart()    ' ""Hello    """ & vbCrLf &
                    "lblMessage2.Text = strGreeting.TrimEnd()    ' ""    Hello""" & vbCrLf &
                    "lblMessage3.Text = strGreeting.Trim()    ' ""Hello"""
                }

            Case "Do While Loop"

                pageTitles = {
                    "Looping Statements",
                    "The Do While Loop"
                }

                pageContents = {
                    "A repetition structure, or loop, causes one or more statements to repeat. Each repetition is called an iteration." &
                    vbCrLf & vbCrLf &
                    "Visual Basic has three types of loops: Do While, Do Until, and For...Next. They differ in how they control the repetition.",
                    "A Do While loop has a Boolean expression that is tested for True or False, and statements that repeat as long as the expression is true." &
                    vbCrLf & vbCrLf &
                    "Dim intCount As Integer = 0" & vbCrLf &
                    "Do While intCount < 10" & vbCrLf &
                    "    lstOutput.Items.Add(""Hello"")" & vbCrLf &
                    "    intCount += 1" & vbCrLf &
                    "Loop"
                }

            Case "For...Next Loop"

                pageTitles = {
                    "For...Next Loop"
                }

                pageContents = {
                    "A For...Next loop sets a start value, compares it to the end value, runs the body, and adds 1 each time. The loop ends when the counter passes the end value." &
                    vbCrLf & vbCrLf &
                    "For intCount = 0 To 9" & vbCrLf &
                    "    MessageBox.Show(""Hello"")" & vbCrLf &
                    "Next"
                }

            Case "Nested Loops"

                pageTitles = {
                    "Nested Loops"
                }

                pageContents = {
                    "A nested loop is a loop inside another loop. The hands of a clock are a good example: the hour hand makes one revolution for every 60 revolutions of the minute hand." &
                    vbCrLf & vbCrLf &
                    "For intHours = 0 To 23" & vbCrLf &
                    "    lblHours.Text = intHours.ToString()" & vbCrLf &
                    "    For intMinutes = 0 To 59" & vbCrLf &
                    "        lblMinutes.Text = intMinutes.ToString()" & vbCrLf &
                    "        For intSeconds = 0 To 59" & vbCrLf &
                    "            lblSeconds.Text = intSeconds.ToString()" & vbCrLf &
                    "        Next" & vbCrLf &
                    "    Next" & vbCrLf &
                    "Next"
                }

            Case "What is an Array?"

                pageTitles = {
                    "What is an Array?"
                }

                pageContents = {
                    "An array is like a group of variables with a single name. It stores multiple values of the same type." &
                    vbCrLf & vbCrLf &
                    "The variables in an array are called elements. You access an element through a subscript (index)." &
                    vbCrLf & vbCrLf &
                    "A one-dimensional array stores a single set of data. A multidimensional array stores multiple sets."
                }

            Case "Declaring an Array"

                pageTitles = {
                    "Declaring an Array"
                }

                pageContents = {
                    "Dim ArrayName(UpperSubscript) As DataType" & vbCrLf &
                    "Dim intHours(6) As Integer" &
                    vbCrLf & vbCrLf &
                    "intHours has seven elements with subscripts 0 through 6." &
                    vbCrLf & vbCrLf &
                    "Default initialization: Integer elements are 0, Decimal elements are 0.0, and String elements are Nothing."
                }

            Case "Initializing an Array"

                pageTitles = {
                    "Initializing an Array",
                    "Named Constants as Subscripts"
                }

                pageContents = {
                    "An array can be initialized when it is declared. Leave the upper subscript blank and the size is implied." &
                    vbCrLf & vbCrLf &
                    "Dim intNumbers() As Integer = { 2, 4, 6, 8, 10, 12 }",
                    "A named constant may be used as the highest subscript, so the size can be changed in one place." &
                    vbCrLf & vbCrLf &
                    "Const intMAX_SUBSCRIPT As Integer = 100" & vbCrLf &
                    "Dim intArray(intMAX_SUBSCRIPT) As Integer"
                }

            Case "One-Dimensional Array"

                pageTitles = {
                    "One-Dimensional Array",
                    "Looping Through an Array"
                }

                pageContents = {
                    "All values in an array are referenced by the same name. Each element is numbered beginning with zero." &
                    vbCrLf & vbCrLf &
                    "Index:  0  1  2  3  4   5" & vbCrLf &
                    "Value:  2  4  6  8  10  12" &
                    vbCrLf & vbCrLf &
                    "AmountDecimal(3) refers to the 4th element, because arrays start with 0.",
                    "The Length property gives the number of elements. A For...Next loop can visit every element." &
                    vbCrLf & vbCrLf &
                    "For intCount = 0 To intNumbers.Length - 1" & vbCrLf &
                    "    lstOutput.Items.Add(intNumbers(intCount))" & vbCrLf &
                    "Next"
                }

            Case "Two-Dimensional Arrays"

                pageTitles = {
                    "Two-Dimensional Arrays",
                    "Looping Through a Two-Dimensional Array"
                }

                pageContents = {
                    "A two-dimensional array has rows and columns. The first subscript is the row and the second is the column." &
                    vbCrLf & vbCrLf &
                    "Dim dblScores(2, 3) As Double" & vbCrLf &
                    "dblScores(2, 1) = 95",
                    "Use one loop inside another: the outer loop goes through the rows and the inner loop goes through the columns." &
                    vbCrLf & vbCrLf &
                    "For intRow = 0 To 2" & vbCrLf &
                    "    For intCol = 0 To 3" & vbCrLf &
                    "        lstOutput.Items.Add(dblScores(intRow, intCol).ToString())" & vbCrLf &
                    "    Next" & vbCrLf &
                    "Next"
                }

            Case "Three-Dimensional Arrays"

                pageTitles = {
                    "Three-Dimensional Arrays and Beyond"
                }

                pageContents = {
                    "You can create arrays with up to 32 dimensions." &
                    vbCrLf & vbCrLf &
                    "Dim intPages(2, 2, 3) As Decimal" &
                    vbCrLf & vbCrLf &
                    "Arrays with more than three dimensions are difficult to visualize, but useful in some programs. For example, a warehouse array can store a part number by pallet, case, row, and column."
                }

            Case "Functions"

                pageTitles = {
                    "Functions",
                    "Function Example"
                }

                pageContents = {
                    "[AccessSpecifier] Function FunctionName([ParameterList]) As DataType" & vbCrLf &
                    "    [Statements]" & vbCrLf &
                    "End Function" &
                    vbCrLf & vbCrLf &
                    "As DataType states the type of the returned value. The value is returned with a Return statement. Functions can also return non-numeric values.",
                    "Function FullName(ByVal strFirst As String, ByVal strLast As String) As String" & vbCrLf &
                    "    Return strFirst & "" "" & strLast" & vbCrLf &
                    "End Function"
                }

            Case "Procedures and Functions with Arrays"

                pageTitles = {
                    "Procedures and Functions with Arrays"
                }

                pageContents = {
                    "Procedures can store data in an array, display its contents, or sum and average its values. Pass the name of the array as the argument." &
                    vbCrLf & vbCrLf &
                    "Sub DisplaySum(ByVal intArray() As Integer)" & vbCrLf &
                    "    Dim intTotal As Integer = 0" & vbCrLf &
                    "    Dim intCount As Integer" & vbCrLf &
                    "    For intCount = 0 To (intArray.Length - 1)" & vbCrLf &
                    "        intTotal += intArray(intCount)" & vbCrLf &
                    "    Next" & vbCrLf &
                    "    MessageBox.Show(""The total is "" & intTotal.ToString())" & vbCrLf &
                    "End Sub"
                }

            Case "Laboratory Activity"

                pageTitles = {
                    "Laboratory Activity"
                }

                pageContents = {
                    "Create an array program that outputs the months in a ListBox." &
                    vbCrLf & vbCrLf &
                    "If you have no computer or Wi-Fi, you may write it by hand, take a picture, and upload it to your personal folder under midterm."
                }

            Case "Dialog Boxes"

                pageTitles = {
                    "Dialog Boxes",
                    "DialogResult Values",
                    "Dialog Box Controls"
                }

                pageContents = {
                    "Windows Forms has built-in dialog boxes for tasks like opening and saving files, printing, and choosing colors and fonts. They reduce the developer's time and workload." &
                    vbCrLf & vbCrLf &
                    "All dialog box classes inherit from the CommonDialog class. ShowDialog displays the dialog at run time and returns a DialogResult value.",
                    "Abort - the user clicked Abort" & vbCrLf &
                    "Cancel - the user clicked Cancel" & vbCrLf &
                    "Ignore - the user clicked Ignore" & vbCrLf &
                    "No - the user clicked No" & vbCrLf &
                    "None - nothing is returned and the dialog keeps running" & vbCrLf &
                    "OK - the user clicked OK" & vbCrLf &
                    "Retry - the user clicked Retry" & vbCrLf &
                    "Yes - the user clicked Yes",
                    "Dialog controls can be added from the Toolbox. They appear in the component tray at the bottom of the Form Designer, not on the form." &
                    vbCrLf & vbCrLf &
                    "ColorDialog - choose a color" & vbCrLf &
                    "FontDialog - choose a font, size, and color" & vbCrLf &
                    "OpenFileDialog - choose a file to open" & vbCrLf &
                    "SaveFileDialog - choose where to save a file" & vbCrLf &
                    "PrintDialog - choose a printer and what to print"
                }

            Case "ColorDialog"

                pageTitles = {
                    "ColorDialog",
                    "ColorDialog Members",
                    "ColorDialog Example"
                }

                pageContents = {
                    "Displays the available colors and lets the user define custom colors. Its main property is Color, which holds the color the user picked.",
                    "Properties: Color, AllowFullOpen, AnyColor, CustomColors, FullOpen, ShowHelp, SolidColorOnly" & vbCrLf &
                    "Methods: Reset, ShowDialog" & vbCrLf &
                    "Event: HelpRequest",
                    "If ColorDialog1.ShowDialog() = DialogResult.OK Then" & vbCrLf &
                    "    Me.BackColor = ColorDialog1.Color" & vbCrLf &
                    "End If"
                }

            Case "FontDialog"

                pageTitles = {
                    "FontDialog",
                    "FontDialog Members",
                    "FontDialog Example"
                }

                pageContents = {
                    "Lets the user choose a font, font size, and color. It returns Font and Color objects. Set ShowColor to True to show the color choice.",
                    "Properties: Font, Color, ShowColor, FontMustExist, MaxSize, MinSize, ShowApply, ShowEffects, ShowHelp" & vbCrLf &
                    "Methods: Reset, ShowDialog" & vbCrLf &
                    "Events: Apply, HelpRequest",
                    "If FontDialog1.ShowDialog() = DialogResult.OK Then" & vbCrLf &
                    "    Label1.Font = FontDialog1.Font" & vbCrLf &
                    "End If"
                }

            Case "OpenFileDialog"

                pageTitles = {
                    "OpenFileDialog",
                    "OpenFileDialog Members",
                    "OpenFileDialog Example"
                }

                pageContents = {
                    "Prompts the user to open a file. It inherits from the abstract class FileDialog, and the file name the user picks is stored in FileName.",
                    "Properties: FileName, Filter, FilterIndex, InitialDirectory, Multiselect, Title, CheckFileExists" & vbCrLf &
                    "Methods: OpenFile, Reset, ShowDialog",
                    "OpenFileDialog1.Filter = ""Text Files|*.txt|All Files|*.*""" & vbCrLf &
                    "If OpenFileDialog1.ShowDialog() = DialogResult.OK Then" & vbCrLf &
                    "    Label1.Text = OpenFileDialog1.FileName" & vbCrLf &
                    "End If"
                }

            Case "SaveFileDialog"

                pageTitles = {
                    "SaveFileDialog",
                    "SaveFileDialog Members",
                    "SaveFileDialog Example"
                }

                pageContents = {
                    "Prompts the user to select a location and a file name for saving a file. It also inherits from FileDialog.",
                    "Properties: FileName, Filter, DefaultExt, InitialDirectory, OverwritePrompt, CreatePrompt, Title" & vbCrLf &
                    "Methods: OpenFile, Reset, ShowDialog",
                    "If SaveFileDialog1.ShowDialog() = DialogResult.OK Then" & vbCrLf &
                    "    Label1.Text = SaveFileDialog1.FileName" & vbCrLf &
                    "End If"
                }

            Case "Midterm Examination"

                pageTitles = {
                    "Midterm Examination"
                }

                pageContents = {
                    "Score: 44"
                }

            Case "Classes in VB.NET"

                pageTitles = {
                    "Classes",
                    "Creating Classes",
                    "Declaring a Class",
                    "Class Members Example",
                    "Objects"
                }

                pageContents = {
                    "A class groups different functions, methods, variables, and properties, which are called its members." &
                    vbCrLf & vbCrLf &
                    "A class encapsulates the members, which can be accessed by an instance of the class, called an object. Classes are the building blocks of object-oriented programming languages.",
                    "Classes provide a way of creating your own types within the .NET Framework. Within a class definition you may include the following:" &
                    vbCrLf & vbCrLf &
                    "Fields" & vbCrLf &
                    "Properties" & vbCrLf &
                    "Methods" & vbCrLf &
                    "Constructors" & vbCrLf &
                    "Events",
                    "To declare a class you use the following syntax:" &
                    vbCrLf & vbCrLf &
                    "Public Class Vehicle" & vbCrLf &
                    "End Class",
                    "Other .NET types can be encapsulated within the class and exposed accordingly:" &
                    vbCrLf & vbCrLf &
                    "Public Class Vehicle" & vbCrLf &
                    "    Private Property _numberOfWheels As Integer" & vbCrLf &
                    "    Private Property _engineSize As Integer" & vbCrLf &
                    "" & vbCrLf &
                    "    Public Sub New(engineSize As Integer, wheels As Integer)" & vbCrLf &
                    "        _numberOfWheels = wheels" & vbCrLf &
                    "        _engineSize = engineSize" & vbCrLf &
                    "    End Sub" & vbCrLf &
                    "" & vbCrLf &
                    "    Public Function DisplayWheelCount() As Integer" & vbCrLf &
                    "        Return _numberOfWheels" & vbCrLf &
                    "    End Function" & vbCrLf &
                    "End Class",
                    "An object is a self-contained component that contains the properties and methods needed to make a certain type of data useful." &
                    vbCrLf & vbCrLf &
                    "A class is a blueprint, template, or set of instructions to build a specific type of object. Every object is built from a class. Each class should be designed and programmed to accomplish one, and only one, thing."
                }

            Case "Abstract Class"

                pageTitles = {
                    "Abstract Class",
                    "MustInherit Example",
                    "Inheriting the Abstract Class",
                    "Using the Derived Class"
                }

                pageContents = {
                    "If classes share common functionality you can group it in a base or abstract class. Abstract classes can contain partial or no implementation at all, and allow the derived type to override the base implementation." &
                    vbCrLf & vbCrLf &
                    "Abstract classes in Visual Basic.NET must be declared as MustInherit and cannot be instantiated.",
                    "Public MustInherit Class Vehicle" & vbCrLf &
                    "    Private Property _numberOfWheels As Integer" & vbCrLf &
                    "    Private Property _engineSize As Integer" & vbCrLf &
                    "" & vbCrLf &
                    "    Public Sub New(engineSize As Integer, wheels As Integer)" & vbCrLf &
                    "        _numberOfWheels = wheels" & vbCrLf &
                    "        _engineSize = engineSize" & vbCrLf &
                    "    End Sub" & vbCrLf &
                    "" & vbCrLf &
                    "    Public Function DisplayWheelCount() As Integer" & vbCrLf &
                    "        Return _numberOfWheels" & vbCrLf &
                    "    End Function" & vbCrLf &
                    "End Class",
                    "A sub type can then inherit this abstract class. Car inherits everything declared in Vehicle, but can only access it based on the underlying access modifier." &
                    vbCrLf & vbCrLf &
                    "Public Class Car" & vbCrLf &
                    "    Inherits Vehicle" & vbCrLf &
                    "    Public Sub New()" & vbCrLf &
                    "        MyBase.New(1600, 4)" & vbCrLf &
                    "    End Sub" & vbCrLf &
                    "End Class" &
                    vbCrLf & vbCrLf &
                    "Vehicle has a constructor with parameters, so Car passes the values to it with MyBase.New.",
                    "A new Car instance is created. The DisplayWheelCount() method is then invoked, which calls the base class Vehicle's implementation." &
                    vbCrLf & vbCrLf &
                    "Dim car As New Car()" & vbCrLf &
                    "car.DisplayWheelCount()"
                }

            Case "Finding and Correcting Errors"

                pageTitles = {
                    "Errors",
                    "Syntax Errors",
                    "Run-time and Logic Errors"
                }

                pageContents = {
                    "Errors or mistakes in a program are often referred to as bugs. They are almost always the fault of the programmer. The process of finding and eliminating errors is called debugging." &
                    vbCrLf & vbCrLf &
                    "Errors can be classified into three major groups:" &
                    vbCrLf & vbCrLf &
                    "Syntax errors" & vbCrLf &
                    "Runtime errors" & vbCrLf &
                    "Logical errors",
                    "A syntax error (or compiler error) is a mistake, such as a misspelled property or keyword, that violates the programming rules of Visual Basic." &
                    vbCrLf & vbCrLf &
                    "Visual Basic points out several types of syntax errors while you enter program statements, and it will not let you run a program until you fix each syntax error.",
                    "A run-time error is a mistake that causes a program to stop unexpectedly during execution. It occurs when an outside event or an undiscovered syntax error forces the program to stop while it is running. For example, misspelling a file name in the System.Drawing.Image.FromFile method, or reading a disk drive that has no disc, generates a run-time error." &
                    vbCrLf & vbCrLf &
                    "A logic error is a human error: a mistake that causes the program code to produce the wrong results. Most debugging efforts are focused on tracking down logic errors introduced by the programmer."
                }

            Case "Identifying Syntax Errors"

                pageTitles = {
                    "Identifying Syntax Errors"
                }

                pageContents = {
                    "VB.NET finds these kinds of errors when it tries to parse your program, and exits with an error message without running anything." &
                    vbCrLf & vbCrLf &
                    "Syntax errors are mistakes in the use of the Visual Basic language. They are like spelling or grammar mistakes in a language such as English. For example, the sentence ""Would you some tea?"" does not make sense because it is missing a verb."
                }

            Case "Identifying Run-time Errors"

                pageTitles = {
                    "Identifying Run-time Errors"
                }

                pageContents = {
                    "If a program is free of syntax errors, it will be run by VB.NET. However, the program may exit unexpectedly during execution if it encounters a runtime error." &
                    vbCrLf & vbCrLf &
                    "A runtime error is a problem that was not detected when the program was parsed, and is only revealed when a particular line is executed. When a program comes to a halt because of a runtime error, we say that it has crashed."
                }

            Case "Identifying Logic Errors"

                pageTitles = {
                    "Identifying Logic Errors"
                }

                pageContents = {
                    "Logic errors in your programs are often the most difficult to fix." &
                    vbCrLf & vbCrLf &
                    "A logic error is the result of faulty reasoning and planning, not a misunderstanding about Visual Basic syntax."
                }

            Case "Try, Catch, Finally"

                pageTitles = {
                    "Error Handling: Try, Catch, Finally",
                    "Example Code"
                }

                pageContents = {
                    "Try" & vbCrLf &
                    "    ' Your program will try to run the code in this block." & vbCrLf &
                    "    ' If any exceptions are thrown, the code in the Catch block is executed," & vbCrLf &
                    "    ' without executing the lines after the one which caused the exception." & vbCrLf &
                    "Catch ex As System.IO.IOException" & vbCrLf &
                    "    ' Each Catch is examined in order to find which one handles the exception." & vbCrLf &
                    "Catch ex As Exception" & vbCrLf &
                    "    ' This block handles all Exception types." & vbCrLf &
                    "    MessageBox.Show(ex.Message)" & vbCrLf &
                    "Finally" & vbCrLf &
                    "    ' A Finally block is always executed, whether or not an Exception occurred." & vbCrLf &
                    "End Try",
                    "Try" & vbCrLf &
                    "    Dim obj = Nothing" & vbCrLf &
                    "    Dim prop = obj.Name    ' throws a NullReferenceException" & vbCrLf &
                    "    Console.WriteLine(""Test."")    ' NOT executed" & vbCrLf &
                    "Catch ex As System.IO.IOException" & vbCrLf &
                    "    ' Code that reacts to IOException." & vbCrLf &
                    "Catch ex As NullReferenceException" & vbCrLf &
                    "    Console.WriteLine(""NullReferenceException: "" & ex.Message)" & vbCrLf &
                    "    Console.WriteLine(""Stack Trace: "" & ex.StackTrace)" & vbCrLf &
                    "Catch ex As Exception" & vbCrLf &
                    "    ' Code that reacts to any other exception." & vbCrLf &
                    "Finally" & vbCrLf &
                    "    Console.WriteLine(""Completed"")" & vbCrLf &
                    "End Try"
                }

            Case "Debugging Mode"

                pageTitles = {
                    "Debugging 101: Using Debugging Mode"
                }

                pageContents = {
                    "One way to identify a logic error is to execute your program code one line at a time and examine the content of one or more variables or properties as they change." &
                    vbCrLf & vbCrLf &
                    "To do this, you can enter debugging mode (or break mode) while your program is running and then view your code in the Code Editor. Debugging mode gives you a close-up look at your program while the Visual Basic compiler is executing it." &
                    vbCrLf & vbCrLf &
                    "You then use debugging mode to find and correct the logic error you discovered."
                }

            Case ".NET Framework"

                pageTitles = {
                    ".NET Framework",
                    "Features of the .NET Framework",
                    "What is .NET?",
                    "Components of the .NET Framework"
                }

                pageContents = {
                    "The .NET Framework is a software development framework from Microsoft. It provides a controlled programming environment where software can be developed, installed, and executed on Windows-based operating systems.",
                    "Language Independence: the Common Language Infrastructure (CLI) specifications allow data types to be exchanged between two programs developed in different languages." &
                    vbCrLf & vbCrLf &
                    "Base Class Library: a library of code for the most common functions, used by programmers to avoid rewriting code." &
                    vbCrLf & vbCrLf &
                    "Ease of Deployment: there are tools to install programs without interfering with previously installed applications." &
                    vbCrLf & vbCrLf &
                    "Security: programs developed in .NET are based on a common security model.",
                    ".NET is central to Microsoft's overall development strategy and is the organization's competition to Java. It is so central to development on Windows platforms that the term's usage depends on context." &
                    vbCrLf & vbCrLf &
                    "Even though it is written as "".NET"", it is not an acronym. It is pronounced ""dot net"" and is sometimes written as dotnet or dot-net.",
                    "The .NET Framework is a platform that provides tools and technologies to develop Windows, Web, and Enterprise applications. It mainly contains two components:" &
                    vbCrLf & vbCrLf &
                    "Common Language Runtime (CLR)" & vbCrLf &
                    ".NET Framework Class Library"
                }

            Case "Multi Document Interface (MDI)"

                pageTitles = {
                    "Multi Document Interface (MDI)",
                    "Parent and Child Forms",
                    "Opening a Child Form"
                }

                pageContents = {
                    "MDI was designed to simplify the exchange of information among documents, all under the same roof." &
                    vbCrLf & vbCrLf &
                    "With the main application, you can maintain multiple open windows, but not multiple copies of the application.",
                    "An MDI application must have at least two forms: the parent form and one or more child forms. There can be many child forms contained within the parent form, but there can be only one parent form." &
                    vbCrLf & vbCrLf &
                    "Example: an Employee Records parent form with the menu Authenticate, Activity, and Records, showing a login form as its child.",
                    "Set the parent form's IsMdiContainer property to True. Then set a child form's MdiParent property before showing it." &
                    vbCrLf & vbCrLf &
                    "Dim child As New Form2()" & vbCrLf &
                    "child.MdiParent = Me" & vbCrLf &
                    "child.Show()"
                }

            Case "Printing"

                pageTitles = {
                    "Printing in the .NET Framework",
                    "Printing a Page"
                }

                pageContents = {
                    "The .NET Framework provides printing controls you can add from the Toolbox:" &
                    vbCrLf & vbCrLf &
                    "PrintDocument - sends output to the printer" & vbCrLf &
                    "PrintDialog - lets the user choose a printer and options" & vbCrLf &
                    "PrintPreviewDialog - shows how the page will look" & vbCrLf &
                    "PageSetupDialog - lets the user set margins and paper",
                    "Call the Print method of the PrintDocument. Its PrintPage event draws what goes on the page." &
                    vbCrLf & vbCrLf &
                    "PrintDocument1.Print()" & vbCrLf &
                    "" & vbCrLf &
                    "Private Sub PrintDocument1_PrintPage(sender As Object, e As Printing.PrintPageEventArgs) Handles PrintDocument1.PrintPage" & vbCrLf &
                    "    e.Graphics.DrawString(""Hello"", New Font(""Arial"", 14), Brushes.Black, 100, 100)" & vbCrLf &
                    "End Sub"
                }

            Case "String Functions"

                pageTitles = {
                    "String Functions"
                }

                pageContents = {
                    "Some of the .NET Framework methods for handling strings and characters:" &
                    vbCrLf & vbCrLf &
                    "Right - the specified number of characters from the right side of a string" & vbCrLf &
                    "RSet - a right-aligned string adjusted to the specified length" & vbCrLf &
                    "RTrim - a copy of a string with no trailing spaces" & vbCrLf &
                    "Space - a string of the specified number of spaces" & vbCrLf &
                    "Split - a zero-based array containing a number of substrings" & vbCrLf &
                    "StrComp - returns -1, 0, or 1 from a string comparison" & vbCrLf &
                    "StrConv - a string converted as specified" & vbCrLf &
                    "StrDup - a character repeated the specified number of times" & vbCrLf &
                    "StrReverse - a string with its characters in reverse order" & vbCrLf &
                    "Trim - a copy of a string with no leading or trailing spaces" & vbCrLf &
                    "UCase - a string converted to uppercase"
                }

            Case "Option Compare"

                pageTitles = {
                    "Option Compare"
                }

                pageContents = {
                    "You can use the Option Compare statement to set whether strings are compared using a case-insensitive text sort order determined by your system's locale (Text), or by the internal binary representations of the characters (Binary)." &
                    vbCrLf & vbCrLf &
                    "The default text comparison method is Binary." &
                    vbCrLf & vbCrLf &
                    "Option Compare Binary    ' default" & vbCrLf &
                    "Option Compare Text"
                }

            Case "UCase and Trim"

                pageTitles = {
                    "UCase",
                    "LTrim, RTrim, and Trim"
                }

                pageContents = {
                    "This example uses the UCase function to return an uppercase version of a string." &
                    vbCrLf & vbCrLf &
                    "' String to convert." & vbCrLf &
                    "Dim LowerCase As String = ""Hello World 1234""" & vbCrLf &
                    "' Returns ""HELLO WORLD 1234""." & vbCrLf &
                    "Dim UpperCase As String = UCase(LowerCase)",
                    "Dim TestString As String = ""  <-Trim->  """ & vbCrLf &
                    "Dim TrimString As String" & vbCrLf &
                    "' Returns ""<-Trim->  ""." & vbCrLf &
                    "TrimString = LTrim(TestString)" & vbCrLf &
                    "' Returns ""  <-Trim->""." & vbCrLf &
                    "TrimString = RTrim(TestString)" & vbCrLf &
                    "' Returns ""<-Trim->""." & vbCrLf &
                    "TrimString = LTrim(RTrim(TestString))" & vbCrLf &
                    "' Trim alone achieves the same result." & vbCrLf &
                    "TrimString = Trim(TestString)"
                }

            Case "What is a Database?"

                pageTitles = {
                    "What is a Database?",
                    "Two Types of Data"
                }

                pageContents = {
                    "A database is a collection of non-redundant data which can be shared by different application systems. It stresses the importance of multiple applications and data sharing." &
                    vbCrLf & vbCrLf &
                    "It is a shared, integrated computer structure that houses a collection of related data.",
                    "A database contains two types of data:" &
                    vbCrLf & vbCrLf &
                    "End-user data - raw facts of interest to the end user" & vbCrLf &
                    "Metadata - data about data, through which the end-user data is integrated and managed"
                }

            Case "Relational Model"

                pageTitles = {
                    "Using Relational Databases",
                    "Highlights of the Relational Model"
                }

                pageContents = {
                    "The most popular data model in a DBMS is the Relational Model. It is based on first-order predicate logic and defines a table as an n-ary relation." &
                    vbCrLf & vbCrLf &
                    "The relational data model is the primary data model used widely around the world for data storage and processing. It is simple and has all the properties and capabilities required to process data with storage efficiency.",
                    "Data is stored in tables called relations." & vbCrLf &
                    "Relations can be normalized." & vbCrLf &
                    "In normalized relations, values saved are atomic values." & vbCrLf &
                    "Each row in a relation contains a unique value." & vbCrLf &
                    "Each column in a relation contains values from the same domain."
                }

            Case "Structured Query Language (SQL)"

                pageTitles = {
                    "Structured Query Language (SQL)"
                }

                pageContents = {
                    "SQL stands for Structured Query Language." & vbCrLf &
                    "It is a standard language for working with database management systems." & vbCrLf &
                    "It is standardized by the American National Standards Institute (ANSI)." & vbCrLf &
                    "It is the language of choice for interacting with database management systems." & vbCrLf &
                    "It consists of a limited set of keywords." & vbCrLf &
                    "Keywords construct statements called database queries." & vbCrLf &
                    "Queries are submitted to the DBMS." & vbCrLf &
                    "In response to queries, the DBMS carries out operations on its data."
                }

            Case "SELECT Statement"

                pageTitles = {
                    "Executing SQL Statements",
                    "SQL Statements and Style",
                    "Calculated Columns"
                }

                pageContents = {
                    "The SELECT statement retrieves data from a database. It is used to select rows, columns, and tables. The most basic format for a single table is:" &
                    vbCrLf & vbCrLf &
                    "SELECT ColumnList" & vbCrLf &
                    "FROM Table" &
                    vbCrLf & vbCrLf &
                    "ColumnList must contain table column names separated by commas. This statement selects the ID and Salary columns from the SalesStaff table:" &
                    vbCrLf & vbCrLf &
                    "SELECT ID, Salary" & vbCrLf &
                    "FROM SalesStaff",
                    "There is no required formatting or capitalization of SQL statements. These queries are equivalent:" &
                    vbCrLf & vbCrLf &
                    "SELECT ID, Salary FROM SalesStaff" & vbCrLf &
                    "select ID, Salary from SalesStaff" & vbCrLf &
                    "Select id, salary from salesstaff" &
                    vbCrLf & vbCrLf &
                    "As a matter of style and readability, you should try to use consistent capitalization.",
                    "You can create new columns from calculated column values. This query multiplies the values of two columns, hoursWorked and hourlyRate, and displays the result as a new column (alias) named payAmount." &
                    vbCrLf & vbCrLf &
                    "SELECT employeeId, hoursWorked * hourlyRate AS payAmount" & vbCrLf &
                    "FROM PayRoll"
                }

            Case "ORDER BY"

                pageTitles = {
                    "Setting the Row Order with ORDER BY"
                }

                pageContents = {
                    "SQL SELECT has an optional ORDER BY clause that affects the order in which rows appear. It appears after the FROM clause. Sort in descending order (high to low) using DESC." &
                    vbCrLf & vbCrLf &
                    "ORDER BY Last_Name, First_Name" & vbCrLf &
                    "ORDER BY Last_Name DESC" &
                    vbCrLf & vbCrLf &
                    "This lists all members by last name, then first name:" &
                    vbCrLf & vbCrLf &
                    "SELECT First_Name, Last_Name, Date_Joined" & vbCrLf &
                    "FROM Members" & vbCrLf &
                    "ORDER BY Last_Name, First_Name"
                }

            Case "WHERE Clause"

                pageTitles = {
                    "Selecting Rows with the WHERE Clause"
                }

                pageContents = {
                    "SQL SELECT has an optional WHERE clause that can be used to select (filter) certain rows. It must use a defined column (in the table or created)." &
                    vbCrLf & vbCrLf &
                    "Displays only the rows where the last name is Gomez:" &
                    vbCrLf & vbCrLf &
                    "WHERE Last_Name = 'Gomez'" &
                    vbCrLf & vbCrLf &
                    "This example selects based on a created field. It selects those being paid more than $1,000:" &
                    vbCrLf & vbCrLf &
                    "SELECT Last_Name, hrsWorked * Rate AS payAmount" & vbCrLf &
                    "FROM Payroll" & vbCrLf &
                    "WHERE payAmount > 1000" & vbCrLf &
                    "ORDER BY Last_Name"
                }

            Case "Adding Rows"

                pageTitles = {
                    "Updating Data in the DataSet",
                    "Adding Rows",
                    "Adding Rows: Example"
                }

                pageContents = {
                    "There are three operations that you can do in a DataSet: Add, Update, and Delete data.",
                    "The following steps are used to add new rows to a table:" &
                    vbCrLf & vbCrLf &
                    "1. Instantiate a DataRow object using the NewRow method of the DataTable." & vbCrLf &
                    "2. Populate the columns with data." & vbCrLf &
                    "3. Call the Add method of the DataRow collection, passing the DataRow object.",
                    "Dim newDataRow As DataRow = dataBooks.Tables(""Titles"").NewRow()" & vbCrLf &
                    "newDataRow(""title"") = ""New York""" & vbCrLf &
                    "newDataRow(""type"") = ""business""" & vbCrLf &
                    "dataBooks.Tables(""Titles"").Rows.Add(newDataRow)"
                }

            Case "Editing Rows"

                pageTitles = {
                    "Editing Rows",
                    "Editing Rows: Example"
                }

                pageContents = {
                    "The following steps are used to edit existing rows in a table:" &
                    vbCrLf & vbCrLf &
                    "1. Call the BeginEdit method of the row." & vbCrLf &
                    "2. Change the data in the columns." & vbCrLf &
                    "3. Call EndEdit or CancelEdit to accept or reject the changes.",
                    "Dim editDataRow As DataRow = dataBooks.Tables(""Titles"").Rows(0)" & vbCrLf &
                    "editDataRow.BeginEdit()" & vbCrLf &
                    "editDataRow(""Title"") = editDataRow(""Title"").ToString() & "" 1""" & vbCrLf &
                    "editDataRow.EndEdit()"
                }

            Case "Deleting Data"

                pageTitles = {
                    "Deleting Data"
                }

                pageContents = {
                    "There are two ways to delete a row: the Remove method and the Delete method." &
                    vbCrLf & vbCrLf &
                    "The Delete method only marks the row for deletion in the DataSet. To delete it permanently, the AcceptChanges method is called. To undo the deletion, the RejectChanges method is invoked."
                }

            Case "Query Builder"

                pageTitles = {
                    "Modifying the Query in a Data Source",
                    "Query Builder",
                    "Adding a Query to a TableAdapter"
                }

                pageContents = {
                    "The dataset schema file contains an SQL query." & vbCrLf &
                    "It is created as part of the schema file." & vbCrLf &
                    "It is named Fill, GetData() by default." & vbCrLf &
                    "Right-click the title bar of the TableAdapter in the schema." & vbCrLf &
                    "Click Configure from the pop-up." & vbCrLf &
                    "Use the Configuration Wizard to change simple queries." & vbCrLf &
                    "Query Builder is often used for complex queries.",
                    "Query Builder is a Visual Studio tool to work with SQL queries. It consists of four sections called panes:" &
                    vbCrLf & vbCrLf &
                    "Diagram pane - displays the tables" & vbCrLf &
                    "Grid pane (Criteria pane) - displays the query in spreadsheet form" & vbCrLf &
                    "SQL pane - shows the actual SQL created" & vbCrLf &
                    "Results pane - shows the data returned by the query",
                    "You can add a new query as well as change an existing one." & vbCrLf &
                    "Right-click the TableAdapter icon in the component tray." & vbCrLf &
                    "Select Add Query." & vbCrLf &
                    "The Search Criteria Builder window appears." & vbCrLf &
                    "Add a WHERE clause to the SELECT statement." & vbCrLf &
                    "Select the New query name to enter a name for the query." & vbCrLf &
                    "The query is made available from the ToolStrip control."
                }

            Case "Command and DataReader"

                pageTitles = {
                    "Command",
                    "DataReader"
                }

                pageContents = {
                    "A Command allows you to perform SQL commands or operations on your database. You can simply use SELECT, or if you want to make changes to your database you can use INSERT, UPDATE, and DELETE.",
                    "A DataReader allows you to access data from the database in a sequential, forward-only manner." &
                    vbCrLf & vbCrLf &
                    "If you want to access a subset of your database, like a table or just records from it, and want to move through it quickly, use a DataReader."
                }

            Case "Using Business Objects"

                pageTitles = {
                    "Using Business Objects",
                    "Approach 2"
                }

                pageContents = {
                    "When using reusable business objects, what is considered best practice when building view models?" &
                    vbCrLf & vbCrLf &
                    "We use an object we call a Builder to build our view models. There is one builder for each logical unit of views (orders, users, etc.), where each unit can contain a number of different view models (an orders unit contains summary, order lines, etc.)." &
                    vbCrLf & vbCrLf &
                    "A builder may pull data through one or more standard business objects in order to build a view model.",
                    "Approach 2: take only the necessary data from the business objects."
                }

            Case "Storing Data in Data Sets"

                pageTitles = {
                    "Filling the DataSet",
                    "The Fill Method"
                }

                pageContents = {
                    "The Data Adapter can Fill a DataSet with records from a table. You only need a single line of code to do this, after the line that creates the adapter:" &
                    vbCrLf & vbCrLf &
                    "da = New OleDb.OleDbDataAdapter(sql, con)" & vbCrLf &
                    "da.Fill(ds, ""AddressBook"")",
                    "As soon as you type the name of your Data Adapter (da), you get a pop-up box of properties and methods. Select Fill from the list, then type a pair of round brackets." &
                    vbCrLf & vbCrLf &
                    "Between the brackets you need two things: the name of your DataSet (ds), and an identifying name. The identifying name can be anything you like. It is only used to identify this particular Data Adapter Fill."
                }

            Case "Accessing Data Set Tables"

                pageTitles = {
                    "Accessing Data Set Tables",
                    "Example: PrintRows"
                }

                pageContents = {
                    "To add tables to the collection, use the Add method of the DataTableCollection. To remove tables, use the Remove method." &
                    vbCrLf & vbCrLf &
                    "The next page prints the row values of every table in a DataSet.",
                    "Private Sub PrintRows(ByVal dataSet As DataSet)" & vbCrLf &
                    "    Dim table As DataTable" & vbCrLf &
                    "    Dim row As DataRow" & vbCrLf &
                    "    Dim column As DataColumn" & vbCrLf &
                    "    ' For each table in the DataSet, print the row values." & vbCrLf &
                    "    For Each table In dataSet.Tables" & vbCrLf &
                    "        For Each row In table.Rows" & vbCrLf &
                    "            For Each column In table.Columns" & vbCrLf &
                    "                Console.WriteLine(row(column))" & vbCrLf &
                    "            Next column" & vbCrLf &
                    "        Next row" & vbCrLf &
                    "    Next table" & vbCrLf &
                    "End Sub"
                }

            Case "Working with Rows"

                pageTitles = {
                    "Working with Rows"
                }

                pageContents = {
                    "To create a new DataRow, you must use the NewRow method to return a new object. The object is automatically configured according to the schema defined for the DataTable through its collection of DataColumn objects." &
                    vbCrLf & vbCrLf &
                    "After creating a new row and setting the values for each column, add the row to the DataRowCollection using the Add method." &
                    vbCrLf & vbCrLf &
                    "Each DataRow in the collection represents a row of data in the table. To commit a change to the value of a column in the row, you must invoke the AcceptChanges method."
                }

            Case "Handling Null Values"

                pageTitles = {
                    "Handling Null Values",
                    "Nulls and Three-Valued Logic"
                }

                pageContents = {
                    "A null value in a relational database is used when the value in a column is unknown or missing.",
                    "Allowing null values in column definitions introduces three-valued logic into your application. A comparison can evaluate to one of three conditions: True, False, or Unknown." &
                    vbCrLf & vbCrLf &
                    "Because null is considered to be unknown, two null values compared to each other are not considered to be equal. In expressions using arithmetic operators, if any of the operands is null, the result is null as well."
                }

            Case "Adding and Deleting Rows"

                pageTitles = {
                    "Adding and Deleting Rows",
                    "Deleting Records"
                }

                pageContents = {
                    "After your dataset is populated with data, you will typically manipulate the data before sending it back to the data source or to another process or application." &
                    vbCrLf & vbCrLf &
                    "Since each record in a dataset is represented by a DataRow object, changes to a dataset are made by updating and deleting individual rows. New records can be inserted by adding new DataRow objects to the Rows collection of the DataTable.",
                    "You can manipulate the collection directly to delete records. However, if you want to send changes to the database or to another process, the dataset has to maintain change information for deleted rows. Data tables therefore provide special methods for deleting records so this information can be retained." &
                    vbCrLf & vbCrLf &
                    "Note: in Windows Forms, the data-binding architecture takes care of sending changes from data-bound controls to the dataset, so you do not have to update the dataset with your own code."
                }

            Case "Navigating Through a Dataset"

                pageTitles = {
                    "Navigating Through a Dataset"
                }

                pageContents = {
                    "You can navigate through the records of a database by incrementing or decrementing the row number of the DataSet."
                }

            Case "Updating the Database with the Adapter"

                pageTitles = {
                    "Updating with the Update Method",
                    "How Update Works",
                    "Refreshing the DataSet"
                }

                pageContents = {
                    "The Update method of the DataAdapter is called to resolve changes from a DataSet back to the data source. Like the Fill method, it takes as arguments an instance of a DataSet, and an optional DataTable object or DataTable name." &
                    vbCrLf & vbCrLf &
                    "The DataSet instance contains the changes that were made, and the DataTable identifies the table to get the changes from. If no DataTable is specified, the first DataTable in the DataSet is used.",
                    "When you call Update, the DataAdapter analyzes the changes and executes the appropriate command (INSERT, UPDATE, or DELETE). For a changed DataRow it uses the InsertCommand, UpdateCommand, or DeleteCommand." &
                    vbCrLf & vbCrLf &
                    "You must explicitly set the commands before calling Update. If Update is called and the appropriate command does not exist (for example, no DeleteCommand for deleted rows), an exception is thrown.",
                    "The Update method resolves your changes back to the data source, but other clients may have modified data since you last filled the DataSet. To refresh your DataSet with current data, use the DataAdapter and the Fill method." &
                    vbCrLf & vbCrLf &
                    "New rows are added to the table, and updated information is incorporated into existing rows. Fill compares the primary key values of the DataSet rows with the rows returned by the SelectCommand: a match updates the existing row (RowState Unchanged), and no match adds a new row (RowState Unchanged)."
                }

            Case "UpdatedRowSource"

                pageTitles = {
                    "Using UpdatedRowSource",
                    "UpdateRowSource Values"
                }

                pageContents = {
                    "You can control how the values returned from the data source are mapped back to the DataTable after a call to Update, by using the UpdatedRowSource property of a DbCommand object." &
                    vbCrLf & vbCrLf &
                    "By setting it to one of the UpdateRowSource enumeration values, you control whether output parameters are ignored or applied to the changed row in the DataSet, and whether the first returned row is applied.",
                    "Both - output parameters and the first returned row may be mapped to the changed row" & vbCrLf &
                    "FirstReturnedRecord - only the data in the first returned row may be mapped" & vbCrLf &
                    "None - any output parameters or returned rows are ignored" & vbCrLf &
                    "OutputParameters - only output parameters may be mapped to the changed row"
                }

            Case "DataAdapter Retrieve and Update"

                pageTitles = {
                    "Use a DataAdapter to Retrieve and Update Data",
                    "TableMappings, FillLoadOption, and Batches"
                }

                pageContents = {
                    "You can use a DataAdapter to retrieve and update data." &
                    vbCrLf & vbCrLf &
                    "The sample uses DataAdapter.AcceptChangesDuringFill to clone the data in the database. If the property is False, AcceptChanges is not called when filling the table, and the newly added rows are treated as inserted rows. The sample uses these rows to insert the new rows into the database.",
                    "The sample uses DataAdapter.TableMappings to define the mapping between the source table and the DataTable." &
                    vbCrLf & vbCrLf &
                    "It uses DataAdapter.FillLoadOption to decide how the adapter fills the DataTable from the DbDataReader. LoadOption.Upsert or LoadOption.PreserveChanges decides whether data from the database is written to the current or the original version." &
                    vbCrLf & vbCrLf &
                    "It also updates the table with DbDataAdapter.UpdateBatchSize to perform batch operations."
                }

            Case "Identity Columns"

                pageTitles = {
                    "What Are Identity Columns?",
                    "Identity vs. GUID"
                }

                pageContents = {
                    "An Identity column is used to provide a unique Integer value that is guaranteed to be unique in the table within the scope of the server, and no further." &
                    vbCrLf & vbCrLf &
                    "If you have several servers spread all over the world, there is no guarantee that the Identity values generated for a CustomerOrders table in Boston will not collide with the values generated for the same table in another identical database in Cleveland.",
                    "If you want a number that is guaranteed to be unique worldwide, you cannot use an Identity without a further qualifier (such as a system ID). Consider a GUID (UNIQUEIDENTIFIER) instead." &
                    vbCrLf & vbCrLf &
                    "GUID identifiers are supported in Microsoft SQL Server and other full-featured DBMS systems, but not in Microsoft Access/JET."
                }

            Case Else

                pageTitles = {"Coming Soon"}
                pageContents = {"This lesson has no content yet."}

        End Select

    End Sub

    Private Sub ShowPage()

        lblTitle.Text = pageTitles(currentPage)
        rtbContent.Text = pageContents(currentPage)
        lblPageNumber.Text = "Page " & (currentPage + 1).ToString() &
                             " of " & pageTitles.Length.ToString()

        btnPrevious.Enabled = (currentPage > 0)
        btnNext.Enabled = (currentPage < pageTitles.Length - 1)

    End Sub

    Private Sub btnPrevious_Click(sender As Object, e As EventArgs) Handles btnPrevious.Click

        If currentPage > 0 Then
            currentPage -= 1
            ShowPage()
        End If

    End Sub

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click

        If currentPage < pageTitles.Length - 1 Then
            currentPage += 1
            ShowPage()
        End If

    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Close()
    End Sub

End Class