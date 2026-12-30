function Add_Product()
{
	if(document.getElementById("ProductCategory").options[document.getElementById("ProductCategory").selectedIndex].text=='Select ...')
	{
		alert("کاربر گرامی : لطفا دسته بندی کالای مورد نظر را انتخاب فرمایید !");
		return;
	}
	if( document.getElementById("ProductDescription").value == "")
	{
		document.getElementById("ProductDescription").value = "-";
	}
	
	if( Number(document.getElementById("ProductStock").value) < 0 )
	{
		alert("کاربر گرامی : مقدار موجودی کالا نمی تواند منفی باشد !");
		return;
	}
	
	document.getElementById("form_loader").style.display="";
	$("#Redir_btn").click();	
}


function Result() {

    if ($("#Hidden_flag").val() == "-1") {

    }

    if ($("#Hidden_flag").val() == "0") {
        show_message("کاربر گرامی : ثبت کالا با خطا مواجه شد .", "invalid", "show");
    }

    if ($("#Hidden_flag").val() == "1") {
        show_message("کاربر گرامی : ثبت کالا با موفقیت انجام شد . در حال انتقال ...", "valid", "show");
        setTimeout(function () { window.location.replace('Product_List'); }, 4000);
    }
}


function show_message(msg, type, show) {
    $("#message_form").html("<h5>" + msg + "</h5>");
    $("#message_form").attr("class", ("msg_form" + " " + type + " " + show));
}