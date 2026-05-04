function togglePassword(inputId, button)
{
    const input = document.getElementById("PasswordVisibilityI");
    const label = document.getElementById("labelId");
    if (input.type === "password")
    {
        input.type = "text";
        //label.innerText = 'новый текст'
    }
    else
    {
        input.type = "password";
        //label.innerText = 'новый текст'
    }
}