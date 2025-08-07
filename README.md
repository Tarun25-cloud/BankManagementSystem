# RazorMvcApp - ASP.NET Core MVC Application

A complete ASP.NET Core MVC application demonstrating Razor pages, modern web development practices, and responsive design.

## Features

- **Razor Pages**: Server-side rendering with Razor syntax
- **Model-View-Controller (MVC)**: Clean separation of concerns
- **Bootstrap 5**: Modern, responsive UI framework
- **Tag Helpers**: Clean, semantic HTML generation
- **Form Validation**: Client-side and server-side validation
- **Responsive Design**: Mobile-first approach
- **Modern JavaScript**: ES6+ features and smooth animations

## Project Structure

```
RazorMvcApp/
├── Controllers/
│   └── HomeController.cs          # Main controller with action methods
├── Models/
│   ├── HomeViewModel.cs           # View model for home page
│   └── ErrorViewModel.cs          # Error handling model
├── Views/
│   ├── Home/
│   │   ├── Index.cshtml           # Home page with model binding
│   │   ├── About.cshtml           # About page with dynamic content
│   │   ├── Contact.cshtml         # Contact form with validation
│   │   └── Privacy.cshtml         # Privacy policy page
│   ├── Shared/
│   │   ├── _Layout.cshtml         # Main layout template
│   │   └── Error.cshtml           # Error page
│   ├── _ViewStart.cshtml          # Sets default layout
│   └── _ViewImports.cshtml        # Common imports and tag helpers
├── wwwroot/
│   ├── css/
│   │   └── site.css               # Custom styles
│   └── js/
│       └── site.js                # Custom JavaScript
├── Program.cs                     # Application startup
├── RazorMvcApp.csproj            # Project file
└── README.md                      # This file
```

## Key Razor Features Demonstrated

### 1. **Strongly Typed Views**
```csharp
@model RazorMvcApp.Models.HomeViewModel
<h1>@Model.Title</h1>
<p>@Model.Message</p>
```

### 2. **Razor Syntax**
```html
@foreach (var feature in Model.Features)
{
    <li class="list-group-item">
        <i class="fas fa-check-circle text-success me-2"></i>
        @feature
    </li>
}
```

### 3. **Tag Helpers**
```html
<a asp-controller="Home" asp-action="About" class="btn btn-primary">Learn More</a>
<form asp-action="Contact" method="post" class="needs-validation" novalidate>
```

### 4. **ViewData and ViewBag**
```csharp
ViewData["Title"] = "Home Page";
ViewData["Message"] = "Your application description page.";
```

### 5. **Layout Pages**
```html
@{
    Layout = "_Layout";
}
```

### 6. **Sections**
```html
@section Scripts {
    <script>
        // Page-specific JavaScript
    </script>
}
```

### 7. **Conditional Rendering**
```html
@if (Model.ShowRequestId)
{
    <p><strong>Request ID:</strong> <code>@Model.RequestId</code></p>
}
```

## Getting Started

### Prerequisites
- .NET 8.0 SDK or later
- Visual Studio 2022 or Visual Studio Code

### Running the Application

1. **Clone or download the project**
2. **Navigate to the project directory**
   ```bash
   cd RazorMvcApp
   ```

3. **Restore dependencies**
   ```bash
   dotnet restore
   ```

4. **Run the application**
   ```bash
   dotnet run
   ```

5. **Open your browser** and navigate to `https://localhost:5001` or `http://localhost:5000`

### Development

- **Hot Reload**: The application supports hot reload for faster development
- **Environment**: Set `ASPNETCORE_ENVIRONMENT=Development` for detailed error pages
- **HTTPS**: The application is configured to use HTTPS in production

## Pages Overview

### Home Page (`/`)
- Displays application features using a strongly typed view model
- Shows current server time with dynamic formatting
- Interactive elements with hover effects
- Responsive card layout

### About Page (`/Home/About`)
- Information about the application and technologies used
- Dynamic content with server-side calculations
- Bootstrap components and responsive design

### Contact Page (`/Home/Contact`)
- Contact form with client-side validation
- Bootstrap form components
- Custom JavaScript for form handling
- Contact information display

### Privacy Page (`/Home/Privacy`)
- Privacy policy with dynamic date formatting
- Clean, readable layout
- Navigation back to other pages

## Technologies Used

- **ASP.NET Core 8.0**: Web framework
- **Razor View Engine**: Server-side templating
- **Bootstrap 5**: CSS framework
- **jQuery**: JavaScript library
- **Font Awesome**: Icon library (referenced)
- **C# 12**: Programming language

## Best Practices Demonstrated

1. **Separation of Concerns**: Clear MVC pattern implementation
2. **Responsive Design**: Mobile-first approach with Bootstrap
3. **Accessibility**: Semantic HTML and ARIA labels
4. **Performance**: Optimized CSS and JavaScript loading
5. **Security**: HTTPS redirection and HSTS headers
6. **Maintainability**: Clean code structure and naming conventions

## Customization

### Adding New Pages
1. Create a new action method in the controller
2. Create a corresponding view in the `Views/Home/` directory
3. Add navigation links in the layout

### Styling
- Modify `wwwroot/css/site.css` for custom styles
- Bootstrap classes are available throughout the application

### JavaScript
- Add custom JavaScript to `wwwroot/js/site.js`
- Use `@section Scripts` in views for page-specific JavaScript

## License

This project is provided as a sample and is free to use for educational and commercial purposes.