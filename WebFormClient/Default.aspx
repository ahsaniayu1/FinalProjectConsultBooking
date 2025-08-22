<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="WebFormClient.Default" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Home - Consultation Booking</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        body {
            background-color: #f8f9fa;
        }

        .main-container {
            height: 100vh;
        }

        .card {
            border: none;
            box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
        }

        .btn-custom {
            padding: 12px 32px;
            font-size: 1.1rem;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container d-flex justify-content-center align-items-center main-container">
            <div class="card text-center p-5">
                <h2 class="mb-4">Welcome to Consultation Portal</h2>
                <p class="mb-4 text-muted">Schedule a car consultation with just a few clicks.</p>
                <a href="BookConsultation.aspx" class="btn btn-primary btn-custom">Book a Consultation</a>
            </div>
        </div>
    </form>
</body>
</html>
