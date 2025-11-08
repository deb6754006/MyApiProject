
    const userName = document.querySelector("#userName")
    const firstName = document.querySelector("#firstName")
    const lastName = document.querySelector("#lastName")
    const password = document.querySelector("#password")




const signUp = async () => {

        const newUser = {
            userName: userName.value,
            firstName: firstName.value,
            lastName: lastName.value,
            password: password.value,
        }
    
   

    alert("fetchh");
    const responsePost = await fetch('https://localhost:44385/api/Users', {
    
    method: 'POST',
    headers: {
        'Content-Type': 'application/json'
        },
    body: JSON.stringify(newUser)
});
    const postData = await responsePost.json();
    alert('POST Data:' + JSON.stringify(postData));
}
////////////////////////////////////////////////////////////////

const RuserName = document.querySelector("#RuserName")
const Rpassword = document.querySelector("#Rpassword")



const signIn = async () => {


    const User = {
        userName: RuserName.value,
        password: Rpassword.value,
    }

    
    alert("send to server: " + JSON.stringify(User));
 // בדיקה
    alert("fetch2");
    const responsePost = await fetch('https://localhost:44385/api/Users/login', {

        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(User)
    });
    if (responsePost.ok) {
        const user = await responsePost.json();
        window.location.href = "userDetails.html?id=" + user.id;
    } else {
        alert("the userName or the Password are not valid!");
    }
}
    






    


   

            

