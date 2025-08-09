# ⏱️ TimerApp – Windows Forms Countdown Timer

A simple yet functional countdown timer built using C# and Windows Forms. This desktop application allows users to input hours, minutes, and seconds, then start, pause, or reset the countdown. Ideal for learning event-driven programming, GUI design, and time-based logic in .NET Framework.

---

## 📌 Features

- ✅ **Start, Stop, Reset** timer controls
- ⌛ **Custom time input** via text boxes (HH:MM:SS)
- 🕒 **Live countdown display** with dynamic label updates
- 🚫 **Input validation** to prevent invalid time entries
- 🔔 **"Time's up!" notification** when countdown completes
- ❌ **Exit button** to close the application gracefully

---

### 🗂️ Project Structure

```
TimerApp/
├── Form1.cs           # Main form with timer logic and UI controls
├── Form1.Designer.cs  # Auto-generated UI layout code
├── Program.cs         # Application entry point
├── TimerApp.csproj    # Project file
```

### 🧠 Core Logic

- **Timer Initialization**  
  ```csharp
  timer = new Timer();
  timer.Interval = 1000; // 1 second
  timer.Tick += Timer_Tick;
  ```

- **Start Button Logic**  
  Parses input, validates it, calculates total milliseconds, and starts the timer.

- **Tick Event Handler**  
  Decrements time every second and updates the label. Stops when time reaches zero.

- **Reset Button**  
  Stops the timer and clears all inputs and labels.

- **Input Validation**  
  Ensures hours ≥ 0, minutes and seconds between 0–59.

---

## 🖥️ User Interface

- `textBox1`: Hours input  
- `textBox2`: Minutes input  
- `textBox3`: Seconds input  
- `button1`: Stop  
- `button2`: Start  
- `button3`: Reset  
- `button4`: Exit  
- `label1`: Countdown display and status messages

---

## 🚀 How to Run

1. Clone the repository:
   ```bash
   git clone https://github.com/SamiUrRehman065/TimerApp.git
   ```
2. Open in Visual Studio.
3. Build and run the project (`F5`).

---

## 🧑‍💻 Developer Reflection

This project helped me reinforce key concepts in Windows Forms development:

- **Event-driven programming**: Handling button clicks and timer ticks.
- **Time calculations**: Converting between hours/minutes/seconds and milliseconds.
- **Modular design**: Separating validation, UI updates, and timer logic.
- **User experience**: Providing clear feedback and preventing invalid input.

I plan to enhance this app with sound alerts, progress bars, and possibly a Pomodoro mode. It’s a great foundation for more advanced time-based utilities.

---


## 📁 Repository Highlights

- Clean and readable code
- Fully functional GUI
- Academic and portfolio-ready
- Easy to extend and maintain

---

## 🛠️ Technologies Used

| Technology      | Purpose                        |
|----------------|--------------------------------|
| C# (.NET Framework) | Core application logic       |
| Windows Forms  | GUI design and event handling  |
| Visual Studio  | Development environment        |

---

## 👤 Author

**Sami Ur Rehman**  
Computer Science student
> “I didn’t just want to pass the course—I wanted to prove to myself that I could build something real, structured, and scalable. This project is my reflection of growth.”  
> — *Sami Ur Rehman*
📍 Karachi, Pakistan  
📧 samiurrehman065@gmail.com  
💼 [GitHub Profile](https://github.com/SamiUrRehman065)

---
## 🤝 Message to Contributors

If you’re a fellow student, developer, or educator who wants to build on this project, I welcome you.

> “Code is not just what we write—it’s what we leave behind for others to build upon.”  
> — *Sami Ur Rehman*

Feel free to fork, improve, or reach out. Let’s keep learning together.
