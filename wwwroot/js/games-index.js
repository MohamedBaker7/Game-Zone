
$(document).ready(function () {
    $('.js-delete').on('click', function () {
        var btn = $(this);
        var id = btn.data('id');

        const sweetAlert = Swal.mixin({
            customClass: {
                confirmButton: "btn btn-danger",
                cancelButton: "btn btn-light"
            },
            buttonsStyling: false
        });

        sweetAlert.fire({
            title: "Are you sure that you need to delete this game?",
            text: "You won't be able to revert this!",
            icon: "warning",
            showCancelButton: true,
            confirmButtonText: "Yes, delete it!",
            cancelButtonText: "No, cancel!",
            reverseButtons: true
        }).then((result) => {
            if (result.isConfirmed) {
                $.ajax({
                    url: '/Games/Delete/' + id,
                    method: 'DELETE',
                    success: function () {
                        sweetAlert.fire(
                            "Deleted!",
                            "Your file has been deleted.",
                            'success'
                        );

                        btn.parents('tr').fadeOut();
                        
                    },
                    error: function () {
                        sweetAlert.fire(
                            "Ooooops...",
                            "Something went wrong",
                            'error'
                        );
                        
                    }
                });
            }
        });
    });
});



