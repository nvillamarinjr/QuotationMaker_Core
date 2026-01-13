function logout() {
    //HttpContext.Session.Clear();
    sessionStorage.clear();
    localStorage.removeItem("isLoggedIn");
    localStorage.removeItem("fullName");

    iziToast.show({
        theme: 'dark',
        icon: 'bi bi-box-arrow-in-right',
        message: 'Signing-out!',
        position: 'topCenter',       
        progressBarColor: 'rgb(0, 255, 184)',
        close: false,        
        timeout: 2000,             
        pauseOnHover: false,         
        drag: false,                
        overlay: true,              
        overlayClose: false,      
        displayMode: 'once',         
    });

    setTimeout(() => {
        window.location.href = "/Home/Login";  
    }, 2000);
}
