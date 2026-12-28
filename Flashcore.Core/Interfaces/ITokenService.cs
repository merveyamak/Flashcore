using System;
using System.Collections.Generic;
using System.Text;
using Flashcore.Core.Entities;

namespace Flashcore.Core.Interfaces;

public interface ITokenService
{
    // Giriş yapan kullanıcıyı ve rollerini alıp, geriye şifrelenmiş token (metin) dönecek
    string CreateToken(AppUser user, IList<string> roles);
}