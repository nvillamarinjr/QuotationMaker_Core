const Toast = Swal.mixin({
    toast: true,
    position: "top-end",
    showConfirmButton: false,
    timer: 1000,
    timerProgressBar: true,
    width: "220px",             // ⬅️ make toast smaller
    customClass: {
        popup: "mini-toast"     // ⬅️ link custom style
    },
    didOpen: (toast) => {
        toast.onmouseenter = Swal.stopTimer;
        toast.onmouseleave = Swal.resumeTimer;
    }
});

toastr.options = {
    "closeButton": true,
    "progressBar": false,
    "positionClass": "toast-bottom-right", // try toast-bottom-right, toast-top-center, etc.
    "preventDuplicates": true,
    "onclick": null,
    "timeOut": 0,
    "extendedTimeOut": 0
    /*"timeOut": "3000", // duration the toast stays*/
};

$('#quotationLogin').on('click', function () {
    var username = $('#username').val();
    var password = $('#password').val();

    if (!username || !password) {
        toastr.warning('Please provide all text fields!','Warning')
    } else
    $.ajax({
        url: '/Login/UserLogin',
        method: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            username: username,
            password: password
        }),
        success: function (data) {

            if (data.success) {
                localStorage.setItem("isLoggedIn", "true");
                localStorage.setItem("fullName", data.fullName);
                localStorage.setItem("IsAdmin", data.isAdmin);

                Toast.fire({
                    icon: "success",
                    title: "Login Successful!"
                });


            setTimeout(() => {
                window.location.href = "/Home/Dashboard";
            }, 1000);

            } else {
                Toast.fire({
                    icon: "error",
                    title: "Invalid Username or Password"
                });
            }
        },
        error: function (err) {
            console.error(err);
            toastr.error("Something went wrong!");
        }
    });
});



if (!localStorage.getItem("isLoggedIn")) {
    window.history.pushState(null, "", window.location.href);
    window.onpopstate = function () {
        window.history.pushState(null, "", window.location.href);
    };
}