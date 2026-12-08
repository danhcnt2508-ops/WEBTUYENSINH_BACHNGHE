using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using WEBTUYENSINH_BACHNGHE.Models;

namespace WEBTUYENSINH_BACHNGHE.Filters
{
    public enum PermissionAction
    {
        View,   // QuyenXem (R)
        Create, // QuyenThem (C)
        Update, // QuyenSua (U)
        Delete  // QuyenXoa (D)
    }

    /// <summary>
    /// Custom Authorize Attribute đối soát quyền động trên bảng PhanQuyenChucNang theo VaiTroID trong Session
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class RbacAuthorizeAttribute : AuthorizeAttribute
    {
        public string FunctionCode { get; set; }
        public PermissionAction ActionType { get; set; } = PermissionAction.View;

        public RbacAuthorizeAttribute(string functionCode, PermissionAction actionType = PermissionAction.View)
        {
            FunctionCode = functionCode;
            ActionType = actionType;
        }

        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            if (httpContext?.Session == null) return false;

            // 1. Kiểm tra đã đăng nhập chưa
            if (httpContext.Session["TaiKhoanID"] == null || httpContext.Session["VaiTroID"] == null)
            {
                return false;
            }

            // Nếu không truyền mã chức năng cụ thể -> chỉ cần đăng nhập hợp lệ
            if (string.IsNullOrWhiteSpace(FunctionCode))
            {
                return true;
            }

            int vaiTroId = Convert.ToInt32(httpContext.Session["VaiTroID"]);

            // 2. Đối soát ma trận quyền thực tế từ SQL Server
            using (var db = new WEBTUYENSINH_BACHNGHEEntities())
            {
                var perm = db.Set<PhanQuyenChucNang>()
                             .FirstOrDefault(p => p.VaiTroID == vaiTroId && p.TenManHinhFunction == FunctionCode);

                if (perm == null) return false;

                switch (ActionType)
                {
                    case PermissionAction.View:
                        return perm.QuyenXem;
                    case PermissionAction.Create:
                        return perm.QuyenThem;
                    case PermissionAction.Update:
                        return perm.QuyenSua;
                    case PermissionAction.Delete:
                        return perm.QuyenXoa;
                    default:
                        return false;
                }
            }
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            if (filterContext.HttpContext.Session["TaiKhoanID"] == null)
            {
                // Chưa đăng nhập -> Chuyển về trang Login kèm ReturnUrl
                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary(new
                    {
                        controller = "Account",
                        action = "Login",
                        returnUrl = filterContext.HttpContext.Request.RawUrl
                    }));
            }
            else
            {
                // Đã đăng nhập nhưng thiếu quyền CRUD -> Chuyển sang trang báo từ chối truy cập
                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary(new
                    {
                        controller = "Account",
                        action = "AccessDenied"
                    }));
            }
        }
    }
}