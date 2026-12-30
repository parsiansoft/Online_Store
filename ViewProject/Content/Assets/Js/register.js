
function Register()
{
	if ( IsMobile($("#UserTel").val()) == false || $("#UserPass").val()== "" ) 
		show_message("کاربر گرامی : لطفا اطلاعات کاربری را به صورت کامل وارد نمایید !", "invalid", "show");
	else if ( $("#UserPass").val() != $("#User_PrePass").val() ) 
		show_message("کاربر گرامی : گذرواژه و تکرار گذرواژه مطابقت ندارد !", "invalid", "show");
	else
	{
		document.getElementById("form_loader").style.display="";
		$("#Redir_btn").click();
	}		
}


function Result()
{

    $("#Hidden_State").val($("#Hidden_flag").val());

    if ($("#Hidden_flag").val() == "-1") {

    }

    if ($("#Hidden_flag").val() == "0")
    {
        show_message("کاربری با شماره مورد نظر قبلا ثبت شده است .", "invalid", "show");
    }

    if ($("#Hidden_flag").val() == "1")
    {
        show_message("کاربر گرامی : ثبت نام با موفقیت انجام شد . در حال انتقال ...", "valid", "show");
        setTimeout(function () { window.location.href = "Login"; }, 4000);
    }
}


function show_message(msg, type, show)
{
    $("#message_form").html("<h5>" + msg + "</h5>");
    $("#message_form").attr("class", ("msg_form" + " " + type + " " + show));
}


// Mobile Format
//------------------------------------------------------------------------
function IsMobile(str){
    if (str == "")
        return false;

    if (str.length < 11)
        return false;

    if (IsAllDigits(str) == false)
        return false;

    if (str.substring(0, 2) != "09")
        return false;

    return true;

}


function IsAllDigits(str) {
    var Digit_Chars = ['0', '1', '2', '3', '4', '5', '6', '7', '8', '9', '٠', '١', '٢', '٣', '٤', '٥', '٦', '٧', '٨', '٩','۰', '۱', '۲', '۳', '۴', '۵', '۶', '۷', '۸', '۹'];

    if (str == "")
        return false;

    var tmp = 0;
    for (var x = 0; x < str.length; x++) {
        for (var y = 0; y < Digit_Chars.length; y++) {
            if (str.charAt(x) == Digit_Chars[y])
                tmp++;
        }
    }
    if (tmp == str.length)
        return true;
    else
        return false;
}

